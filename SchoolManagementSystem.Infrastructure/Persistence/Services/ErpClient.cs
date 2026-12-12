using System.Globalization;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using SchoolManagementSystem.Application.School.Plots.Erp;

namespace SchoolManagementSystem.Infrastructure.Persistence.Services;

/// <summary>
/// Calls the Principal Group ERP API the same way its own web app does:
/// POST Auth/login for a JWT, then GETs with "Authorization: Bearer".
/// Config: Erp:BaseUrl, Erp:UserName, Erp:Password, Erp:CompanyId.
/// </summary>
public class ErpClient : IErpClient
{
    private const string DefaultBaseUrl = "https://erpapi.principalgrouperp.com/api/";

    // One login is shared by every request; the ERP token lasts far longer than a sync.
    private static readonly SemaphoreSlim LoginLock = new(1, 1);
    private static string? _token;

    private readonly HttpClient _http;
    private readonly IConfiguration _configuration;

    public ErpClient(HttpClient http, IConfiguration configuration)
    {
        _http = http;
        _configuration = configuration;
        var baseUrl = configuration["Erp:BaseUrl"];
        _http.BaseAddress ??= new Uri(string.IsNullOrWhiteSpace(baseUrl) ? DefaultBaseUrl : baseUrl.TrimEnd('/') + "/");
        _http.Timeout = TimeSpan.FromSeconds(60);
    }

    public async Task<List<ErpPlotRow>> GetCustomerPlotsAsync(CancellationToken cancellationToken)
    {
        var rows = await GetArrayAsync("Plots/GetCustomerPlots", cancellationToken);
        return rows.Select(x => new ErpPlotRow
        {
            Id = Str(x, "id") ?? Str(x, "plotId"),
            CustomerId = Long(x, "customerId"),
            PlotOwner = Str(x, "plotOwner"),
            ProjectName = Str(x, "projectName"),
            PlotName = Str(x, "plotName"),
            PlotNumber = Str(x, "plotNumber"),
            FileNo = Str(x, "fileNo"),
            Road = Str(x, "road"),
            Block = Str(x, "block"),
            PlotSize = Dec(x, "plotSize"),
            Facing = Str(x, "facing"),
            PerKathaPrice = Dec(x, "perKathaPrice"),
            TotalPrice = Dec(x, "totalPrice"),
            BookingMoney = Dec(x, "bookingMoney"),
            DownPayment = Dec(x, "downPayment"),
            SaleStatus = Str(x, "saleStatus"),
            RawJson = x.GetRawText(),
        }).ToList();
    }

    public async Task<List<ErpSummaryRow>> GetLedgerSummaryAsync(CancellationToken cancellationToken)
    {
        var rows = await GetArrayAsync("CustomerLedger/GetCustomerLedgerSummaryReport", cancellationToken);
        return rows.Select(x => new ErpSummaryRow
        {
            CustomerId = Long(x, "customerId"),
            CustomerName = Str(x, "customerName"),
            ProjectName = Str(x, "projectName"),
            FileNo = Str(x, "fileNo"),
            PlotNumber = Str(x, "plotNumber"),
            Block = Str(x, "block"),
            Phone = Str(x, "phone"),
            RefName = Str(x, "refName"),
            FirstPayDate = Date(x, "firstPayDate"),
            LastPayDate = Date(x, "lastPayDate"),
            Installment = (int)Dec(x, "installment"),
            PlotSize = Dec(x, "plotSize"),
            TotalBill = Dec(x, "totalBill"),
            TotalReceive = Dec(x, "totalReceive"),
            TotalDue = Dec(x, "totalDue"),
            RawJson = x.GetRawText(),
        }).ToList();
    }

    public async Task<List<ErpLedgerRow>> GetCustomerLedgerAsync(long customerId, DateTime from, DateTime to, CancellationToken cancellationToken)
    {
        var url = $"CustomerLedger/GetCustomerLedgerMapInfo?customerId={customerId}&fDate={from:yyyy-MM-dd}&tDate={to:yyyy-MM-dd}";
        var rows = await GetArrayAsync(url, cancellationToken);
        return rows.Select(x => new ErpLedgerRow
        {
            Id = Str(x, "id") ?? Str(x, "customerLedgerId") ?? Str(x, "ledgerId"),
            EntryDate = Date(x, "entryDate") ?? Date(x, "date") ?? Date(x, "voucherDate"),
            Remarks = Str(x, "remarks"),
            PaymentType = Str(x, "paymentType"),
            LedgerType = Str(x, "ledgerType"),
            MemoNo = Str(x, "memoNo"),
            VoucherCode = Str(x, "voucherCode") ?? Str(x, "voucherNo"),
            DebitAmount = Dec(x, "debitAmount"),
            CreditAmount = Dec(x, "creditAmount"),
            Address = Str(x, "address"),
            RawJson = x.GetRawText(),
        }).ToList();
    }

    private async Task<List<JsonElement>> GetArrayAsync(string url, CancellationToken cancellationToken)
    {
        var response = await SendAsync(url, await TokenAsync(false, cancellationToken), cancellationToken);
        if (response.StatusCode == HttpStatusCode.Unauthorized)
        {
            response.Dispose();
            response = await SendAsync(url, await TokenAsync(true, cancellationToken), cancellationToken);
        }
        using (response)
        {
            if (!response.IsSuccessStatusCode)
                throw new ErpException($"ERP request {url.Split('?')[0]} failed with HTTP {(int)response.StatusCode}.");
            using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync(cancellationToken));
            var root = doc.RootElement;
            // Some ERP endpoints wrap the list, e.g. { data: [...] }.
            if (root.ValueKind == JsonValueKind.Object)
                root = root.EnumerateObject().FirstOrDefault(p => p.Value.ValueKind == JsonValueKind.Array).Value;
            return root.ValueKind == JsonValueKind.Array ? root.EnumerateArray().Select(x => x.Clone()).ToList() : new();
        }
    }

    private Task<HttpResponseMessage> SendAsync(string url, string token, CancellationToken cancellationToken)
    {
        var request = new HttpRequestMessage(HttpMethod.Get, url);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return _http.SendAsync(request, cancellationToken);
    }

    private async Task<string> TokenAsync(bool forceLogin, CancellationToken cancellationToken)
    {
        var current = _token;
        if (!forceLogin && current is not null) return current;
        await LoginLock.WaitAsync(cancellationToken);
        try
        {
            // Another request may have logged in while this one waited.
            if (_token is not null && _token != current) return _token;

            var userName = _configuration["Erp:UserName"];
            var password = _configuration["Erp:Password"];
            if (string.IsNullOrWhiteSpace(userName) || string.IsNullOrWhiteSpace(password))
                throw new ErpException("ERP login is not configured. Set Erp:UserName and Erp:Password (and Erp:CompanyId) in the API settings.");
            int.TryParse(_configuration["Erp:CompanyId"], out var companyId);

            using var response = await _http.PostAsJsonAsync("Auth/login", new { userName, password, companyId }, cancellationToken);
            if (!response.IsSuccessStatusCode)
                throw new ErpException($"ERP login failed with HTTP {(int)response.StatusCode}. Check Erp:UserName, Erp:Password and Erp:CompanyId.");
            using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync(cancellationToken));
            var token = Str(doc.RootElement, "token");
            if (string.IsNullOrWhiteSpace(token)) throw new ErpException("ERP login returned no token.");
            _token = token;
            return token;
        }
        finally
        {
            LoginLock.Release();
        }
    }

    private static JsonElement? Prop(JsonElement row, string name)
    {
        if (row.ValueKind != JsonValueKind.Object) return null;
        foreach (var p in row.EnumerateObject())
            if (string.Equals(p.Name, name, StringComparison.OrdinalIgnoreCase)) return p.Value;
        return null;
    }

    private static string? Str(JsonElement row, string name)
    {
        var v = Prop(row, name);
        if (v is null) return null;
        var text = v.Value.ValueKind switch
        {
            JsonValueKind.String => v.Value.GetString(),
            JsonValueKind.Number => v.Value.GetRawText(),
            _ => null,
        };
        return string.IsNullOrWhiteSpace(text) ? null : text.Trim();
    }

    private static decimal Dec(JsonElement row, string name)
    {
        var v = Prop(row, name);
        if (v is null) return 0;
        if (v.Value.ValueKind == JsonValueKind.Number && v.Value.TryGetDecimal(out var d)) return d;
        return decimal.TryParse(Str(row, name), NumberStyles.Any, CultureInfo.InvariantCulture, out d) ? d : 0;
    }

    private static long Long(JsonElement row, string name) => (long)Dec(row, name);

    private static readonly string[] DateFormats = { "dd/MM/yyyy", "d/M/yyyy", "MM/dd/yyyy", "yyyy-MM-dd" };

    private static DateTime? Date(JsonElement row, string name)
    {
        var text = Str(row, name);
        if (text is null) return null;
        if (DateTime.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.None, out var date) && text.Contains('-'))
            return date.Date;
        if (DateTime.TryParseExact(text, DateFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out date))
            return date.Date;
        return null;
    }
}
