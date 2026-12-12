using MediatR;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using SchoolManagementSystem.Application.GS.Divisions.Commands;
using SchoolManagementSystem.Infrastructure.Common;
using SchoolManagementSystem.Infrastructure.DependencyContainers;
using SchoolManagementSystem.Infrastructure.Persistence;
using SchoolManagementSystem.Infrastructure.Persistence.Services;
using System.Reflection;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// Add DbContext
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddDbContext<AttendanceDbContext>(options =>
{
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("AttendanceConnection"));//AttendanceConnection
});

builder.Services.AddHostedService<AttendanceSmsBackgroundService>();

builder.Services.AddHttpClient<ISmsService, SmsService>();
builder.Services.AddHttpClient<SchoolManagementSystem.Application.School.Plots.Erp.IErpClient, ErpClient>();

// Configure CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AppCORSPolicy", policy =>
    {
        policy.WithOrigins("http://localhost:4200", "https://sms.edugateserp.com", "http://sms.edugateserp.com", "http://localhost:5015")
              .AllowAnyMethod()
              .AllowAnyHeader();
        // .AllowCredentials(); // Use only if needed
    });
});
builder.Services.AddHttpContextAccessor();

builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "SMS " + builder.Environment.EnvironmentName + " API ", Version = "v1" });
    c.ResolveConflictingActions(apiDescriptions => apiDescriptions.First());
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme()
    {
        Description = "JWT Authorization header using the Bearer scheme. Example: \"Authorization: Bearer {token}\"",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement{
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference
                            {
                                Type = ReferenceType.SecurityScheme,
                                Id = "Bearer"
                            },
                            Scheme = "oauth2",
                            Name = "Bearer",
                            In = ParameterLocation.Header,

                        },
                        new List<string>()
                    }
                });
});

//builder.Services.AddScoped<IUrlHelper>(factory =>
//{
//    var actionContext = factory.GetService<IActionContextAccessor>()
//        .ActionContext;
//    return new UrlHelper(actionContext);
//});

//Initialize JWT Authentication
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(jwtBearerOptions =>
{
    jwtBearerOptions.TokenValidationParameters = new TokenValidationParameters()
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,

        ValidIssuer = "test",
        ValidAudience = "test",
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("this is my custom Secret key for authentication"))
    };
});


// Configure Swagger
//builder.Services.AddEndpointsApiExplorer();
//builder.Services.AddSwaggerGen(options =>
//{
//    options.SwaggerDoc("v1", new OpenApiInfo
//    {
//        Title = "SchoolManagementSystem API",
//        Version = "v1",
//        Description = "API for SchoolManagementSystem application"
//    });
//});

#region MediatR registration
builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));
builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(typeof(InsertDivisionCommand).Assembly));


//builder.Services.AddMediatR(typeof(GetDivisionListQuery).GetTypeInfo().Assembly);
#endregion

// Dependency Injection Registrations
ContextDependencyContainer.RegisterServices(builder.Services);
RepositoryDependencyContainer.RegisterServices(builder.Services);
ServiceDependencyContainer.RegisterServices(builder.Services);

var app = builder.Build();
//if (app.Environment.IsDevelopment())
//{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "PIP");
    });
//}

// Configure the HTTP request pipeline
//if (app.Environment.IsDevelopment())
//{
//    app.UseSwagger();
//    app.UseSwaggerUI(c =>
//    {
//        c.SwaggerEndpoint("/swagger/v1/swagger.json", "SchoolManagementSystem v1");
//    });
//}

app.UseHttpsRedirection();

// Middleware ordering is important!
app.UseRouting();

app.UseCors("AppCORSPolicy");
#region Authentication & Authorization
app.UseAuthentication();
app.UseAuthorization();
#endregion
app.UseStaticFiles();
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(
        Path.Combine(builder.Environment.WebRootPath, "uploads")),
    RequestPath = "/uploads"
});
app.MapControllers();

app.Run();