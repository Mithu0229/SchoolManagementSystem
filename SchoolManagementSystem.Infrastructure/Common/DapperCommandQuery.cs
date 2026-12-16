using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using SchoolManagementSystem.Application.Common;
using SchoolManagementSystem.Domain.Entities.Schools;
using System.Collections;
using System.Data;
using System.Net.Sockets;
using System.Text.Json;


namespace SchoolManagementSystem.Infrastructure.Common;
public class DapperCommandQuery : IDapperCommandQuery
{
    private readonly ApplicationDbContext _context;
    public DapperCommandQuery(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<CustomReponse> RunSpAsync(string spName, bool IsparametersExists, string param)
    {
        try
        {

            var results = new object();
            using (var con = new SqlConnection(_context.Database.GetConnectionString()))
            {
                await con.OpenAsync();
                if (IsparametersExists)
                {
                    var parameters = new DynamicParameters();
                    parameters.Add("@id", param!);
                    results = await con.QueryAsync<object>(spName, parameters, commandType: CommandType.StoredProcedure);
                }
                else
                {
                    results = await con.QueryAsync<object>(spName, param);

                }
                await con.CloseAsync();
            }
            return new CustomReponse
            {
                Data = JsonSerializer.Serialize(new
                {
                    Data = results,
                })
            };

        }
        catch (Exception ex)
        {
            //_logger.LogError(ex.Message + " ~ " + ex.InnerException);
            throw;
        }
    }

    public async Task<CustomReponse> RunSpAsync(string spName, int pg, int length, string searchVal, object value)
    {
        try
        {

            var results = new object();
            int totalRecords = 0;
            int filteredRecords = 0;
            using (var con = new SqlConnection(_context.Database.GetConnectionString()))
            {
                con.Open();
                var parameters = new DynamicParameters();
                parameters.Add("@pg", pg!);
                parameters.Add("@len", length!);
                parameters.Add("@sv", searchVal!);
                parameters.Add("@totalrows", dbType: DbType.Int32, direction: ParameterDirection.Output);
                results = await con.QueryAsync<object>(spName, parameters);
                totalRecords = parameters.Get<int>("totalrows");
                IEnumerable<object> enumerable = ((IEnumerable)results).Cast<object>();
                filteredRecords = enumerable.Count();
                con.Close();
            }
            return new CustomReponse
            {
                Data = JsonSerializer.Serialize(new
                {
                    Data = results,
                }),
                TotalRecords = totalRecords,
                FilteredRecords = filteredRecords
            };
        }
        catch (Exception)
        {

            throw;
        }
    }

    public async Task<CustomReponse> RunSpAsync(string spName, int flag, string pageUrl, Guid targetId)
    {
        try
        {

            var results = new object();
         
            using (var con = new SqlConnection(_context.Database.GetConnectionString()))
            {
                con.Open();
                var parameters = new DynamicParameters();
                parameters.Add("@flag", flag!);
                parameters.Add("@MenuURL", pageUrl!);
                parameters.Add("@TargetId", targetId!);
                results = await con.QueryAsync<object>(spName, parameters);
                IEnumerable<object> enumerable = ((IEnumerable)results).Cast<object>();
                con.Close();
            }
            return new CustomReponse
            {
                Data = JsonSerializer.Serialize(new
                {
                    Data = results,
                }),
            };
        }
        catch (Exception)
        {

            throw;
        }
    }

    public async Task<int> ExecuteAsync(string Query, IDictionary<string, object> parameters, CommandType commandType, string? SQLConnectionstr)
    {
        try
        {
            int affectedRows = 0;
            using (var db = new SqlConnection(_context.Database.GetConnectionString()))
            {
                await db.OpenAsync();
                affectedRows = parameters == null ? await db.ExecuteAsync(Query, commandType: commandType) : await db.ExecuteAsync(Query, parameters, commandType: commandType);
                await db.CloseAsync();
            }
            return affectedRows;
        }
        catch (Exception ex)
        {
            throw;
        }
    }

    public async Task<string> ExecuteScalarAsync(string Query, IDictionary<string, object> parameters, CommandType commandType, string? SQLConnectionstr)
    {
        try
        {
            string data = string.Empty;

            using (var db = new SqlConnection(_context.Database.GetConnectionString()))
            {
                await db.OpenAsync();
                data = parameters == null ? await db.ExecuteScalarAsync<string>(Query, commandType: commandType) : await db.ExecuteScalarAsync<string>(Query, parameters, commandType: commandType);
                await db.CloseAsync();
            }
            return data;
        }
        catch (Exception ex)
        {
            throw;
        }
    }

    public async Task<IEnumerable<T>> GetDataListAsync<T>(string Query, IDictionary<string, object> parameters, CommandType commandType, string? SQLConnectionstr)
    {

        try
        {
            using (var db = new SqlConnection(_context.Database.GetConnectionString()))
            {
                await db.OpenAsync();
                IEnumerable<T> data = parameters == null ? await db.QueryAsync<T>(Query, commandType: commandType) : await db.QueryAsync<T>(Query, parameters, commandType: commandType);
                await db.CloseAsync();
                return data;

            }
        }
        catch (Exception ex)
        {
            throw;
        }
    }

    public async Task<DataSet> GetDataSetAsync(string Query, IDictionary<string, object> parameters, CommandType commandType, string? SQLConnectionstr)
    {

        try
        {
            using (var db = new SqlConnection(_context.Database.GetConnectionString()))
            {
                await db.OpenAsync();
                IDataReader list = parameters == null ? await db.ExecuteReaderAsync(Query, commandType: commandType) : await db.ExecuteReaderAsync(Query, parameters, commandType: commandType);
                DataSet dataset = ConvertDataReaderToDataSet(list);
                await db.CloseAsync();
                return dataset;
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    private DataSet ConvertDataReaderToDataSet(IDataReader data)
    {
        DataSet ds = new DataSet();
        int i = 0;
        while (!data.IsClosed)
        {
            ds.Tables.Add("Table" + i.ToString());
            ds.EnforceConstraints = false;
            ds.Tables[i].Load(data);
            i++;
        }
        return ds;
    }


    public async Task<List<T>> GetDataListAsync<T>(string query, object value, CommandType text)
    {
        int maxRetries = 3;
        int retryDelayMs = 1000;

        for (int attempt = 1; attempt <= maxRetries; attempt++)
        {
            try
            {
                using (var db = new SqlConnection(_context.Database.GetConnectionString()))
                {
                    await db.OpenAsync();
                    if (db.State != ConnectionState.Open)
                    {
                        throw new InvalidOperationException("Failed to open database connection.");
                    }
                    var data = await db.QueryAsync<T>(query, value, commandType: text);
                    return data.ToList();
                }
            }
            catch (SqlException ex) when (ex.InnerException is SocketException && attempt < maxRetries)
            {
                Console.WriteLine($"Retry {attempt}/{maxRetries} for query due to SocketException: {ex.Message}");
                await Task.Delay(retryDelayMs);
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to execute query after {attempt} attempts: {ex.Message}", ex);
            }
        }

        throw new Exception($"Failed to execute query after {maxRetries} attempts.");
    }

    #region New Mechanism
    public async Task<PagedResult<T>> GetPagedAsync<T>(
        string storedProcedure,
        PagedRequest request,
        Func<DynamicParameters>? extraParams = null)
    {
        using var connection = new SqlConnection(_context.Database.GetConnectionString());
        var parameters = new DynamicParameters();
        parameters.Add("p_page", request.Page);
        parameters.Add("p_length", request.PageSize);
        parameters.Add("p_sort", request.SortColumn);
        parameters.Add("p_direction", request.SortDirection);
        parameters.Add("p_search", request.Search ?? "");

        // Add any extra parameters
        if (extraParams != null)
        {
            var extraParameters = extraParams();
            foreach (var paramName in extraParameters.ParameterNames)
            {
                parameters.Add(paramName, extraParameters.Get<object>(paramName));
            }
        }

        var result = await connection.QueryAsync<T>(storedProcedure, parameters, commandType: CommandType.StoredProcedure);

        // Fix: Removed reliance on 'TotalCount' property in 'T' and used a separate query or parameter for total count.
        var total = parameters.Get<int>("p_total_count"); // Assuming the stored procedure sets this output parameter.
        return new PagedResult<T>
        {
            Items = result.ToList(),
            TotalRecord = total,
            Page = request.Page,
            PageSize = request.PageSize
        };
    }

    public async Task<PagedResult<T>> GetPagedAsync<T>(string storedFunctionName, PagedRequest request)
    {
        using var conn = new SqlConnection(_context.Database.GetConnectionString());
        var parameters = new DynamicParameters();
        parameters.Add("p_page", request.Page);
        parameters.Add("p_length", request.PageSize);
        parameters.Add("p_sort", request.SortColumn);
        parameters.Add("p_direction", request.SortDirection);
        parameters.Add("p_search", request.Search ?? "");

        string sql = $"SELECT * FROM {storedFunctionName}(@p_page, @p_length, @p_sort, @p_direction, @p_search)";
        var result = await conn.QueryAsync<T>(sql, parameters);
        var items = result.ToList();

        int total = 0;
        if (items.Count > 0)
        {
            var prop = typeof(T).GetProperty("TotalCount");
            if (prop != null)
            {
                total = Convert.ToInt32(prop.GetValue(items[0]));
            }
        }

        return new PagedResult<T>
        {
            Items = items,
            TotalRecord = total,
            Page = request.Page,
            PageSize = request.PageSize
        };
    }

    #endregion



}



public class AttendanceSmsBackgroundService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<AttendanceSmsBackgroundService> _logger;

    private readonly IConfiguration _configuration;

    public AttendanceSmsBackgroundService(
        IServiceScopeFactory scopeFactory,
        ILogger<AttendanceSmsBackgroundService> logger, IConfiguration configuration)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
        _configuration = configuration;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Attendance SMS Service Started");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var punchDateConfig = _configuration["SmsSettings:punchDate"];
                DateTime? defaultPunchDate = null;
                if (DateTime.TryParse(punchDateConfig, out var parsedPunchDate))
                {
                    defaultPunchDate = parsedPunchDate.Date;
                }

                using var scope = _scopeFactory.CreateScope();

                var appdb = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                var thddb = scope.ServiceProvider.GetRequiredService<AttendanceDbContext>();
                var smsService = scope.ServiceProvider.GetRequiredService<ISmsService>();

                var today = DateTime.Today;
                var todayEnd = today.AddDays(1);

                var query = thddb.IclockTransactions.AsQueryable();
                if (defaultPunchDate.HasValue)
                {
                    var targetDate = defaultPunchDate.Value.Date;
                    var targetEnd = targetDate.AddDays(1);

                    //query = query.Where(x =>
                    //    (x.PunchTime >= today && x.PunchTime < todayEnd) ||
                    //    (x.PunchTime >= targetDate && x.PunchTime < targetEnd));

                    query = query.Where(x =>
                        x.PunchTime.Date == today ||
                        x.PunchTime.Date == targetDate);
                }
                else
                {
                    query = query.Where(x => x.PunchTime >= today && x.PunchTime < todayEnd);
                }

                var transactions = await query
                    .OrderBy(x => x.Id)
                    .ToListAsync(stoppingToken);

                // 1. Save transactions list data into AttendanceLogs table (default isSent = false)
                // Duplicate check on emp_code (Student_code) and Punch_time
                if (transactions.Count > 0)
                {
                    var attendanceLogQuery = appdb.AttendanceLogs.AsQueryable();
                    if (defaultPunchDate.HasValue)
                    {
                        var targetDate = defaultPunchDate.Value.Date;
                        var targetEnd = targetDate.AddDays(1);

                        attendanceLogQuery = attendanceLogQuery.Where(x =>
                            (x.Punch_time >= today && x.Punch_time < todayEnd) ||
                            (x.Punch_time >= targetDate && x.Punch_time < targetEnd));
                    }
                    else
                    {
                        attendanceLogQuery = attendanceLogQuery.Where(x => x.Punch_time >= today && x.Punch_time < todayEnd);
                    }

                    var existingLogs = await attendanceLogQuery
                        .Select(x => new { x.Student_code, x.Punch_time })
                        .ToListAsync(stoppingToken);

                    var existingLogKeys = existingLogs
                        .Where(x => !string.IsNullOrWhiteSpace(x.Student_code))
                        .Select(x => (StudentCode: x.Student_code!.Trim(), PunchTime: x.Punch_time))
                        .ToHashSet();

                    var newLogs = new List<AttendanceLog>();
                    foreach (var tran in transactions)
                    {
                        if (string.IsNullOrWhiteSpace(tran.EmpCode))
                            continue;

                        var empCode = tran.EmpCode.Trim();
                        var key = (StudentCode: empCode, PunchTime: tran.PunchTime);

                        if (!existingLogKeys.Contains(key))
                        {
                            newLogs.Add(new AttendanceLog
                            {
                                Id = tran.Id,
                                Student_code = empCode,
                                Punch_time = tran.PunchTime,
                                IsSent = false
                            });
                            existingLogKeys.Add(key);
                        }
                    }

                    if (newLogs.Count > 0)
                    {
                        await appdb.AttendanceLogs.AddRangeAsync(newLogs, stoppingToken);
                        await appdb.SaveChangesAsync(stoppingToken);
                        _logger.LogInformation("Saved {Count} new attendance logs.", newLogs.Count);
                    }
                }

                // 2. Send message based on AttendanceLogs list where isSent is false, then update isSent to true
                var unsentLogs = await appdb.AttendanceLogs
                    .Where(x => !x.IsSent)
                    .OrderBy(x => x.Id)
                    .Take(100)
                    .ToListAsync(stoppingToken);

                foreach (var log in unsentLogs)
                {
                    try
                    {
                        if (string.IsNullOrWhiteSpace(log.Student_code))
                            continue;

                        var student = await appdb.StudentInfo
                            .FirstOrDefaultAsync(x => x.StdCID == log.Student_code, stoppingToken);

                        if (student == null)
                        {
                            _logger.LogWarning("Student with StdCID {StudentCode} not found for AttendanceLog ID {LogId}.", log.Student_code, log.Id);
                            continue;
                        }

                        if (string.IsNullOrWhiteSpace(student.StudentPhone))
                        {
                            _logger.LogWarning("Student {StudentName} (StdCID: {StudentCode}) does not have a phone number.", student.FullName, log.Student_code);
                            continue;
                        }

                        var message =
                            $"Dear Parent,\n\n" +
                            $"{student.FullName} entered school successfully.\n" +
                            $"Time : {log.Punch_time:dd-MMM-yyyy hh:mm tt}";

                        bool sent = await smsService.SendSmsAsync(
                            student.StudentPhone,
                            message);

                        if (sent)
                        {
                            log.IsSent = true;

                            var smsHistory = new SMSHistory
                            {
                                Id = Guid.NewGuid(),
                                SMSType = "Attendance",
                                Message = message,
                                Phone = student.StudentPhone,
                                StudentId = student.Id,
                                IsActive = true
                            };

                            await appdb.SMSHistories.AddAsync(smsHistory, stoppingToken);
                            await appdb.SaveChangesAsync(stoppingToken);

                            _logger.LogInformation("Attendance SMS sent to {Phone} for student {StudentCode}.", student.StudentPhone, log.Student_code);
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "SMS Send Error for AttendanceLog ID {LogId}", log.Id);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Background Service Error");
            }

            await Task.Delay(10800, stoppingToken);
        }
    }
}
