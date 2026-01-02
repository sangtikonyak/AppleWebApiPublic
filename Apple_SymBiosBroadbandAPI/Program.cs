using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Serilog;
using SymBiosBroadbandAPI2.Config;
using SymBiosBroadbandAPI2.DBContextConfig;
using SymBiosBroadbandAPI2.Jwt_Filter;
using SymBiosBroadbandAPI2.Models.BillNotifierModel;
using SymBiosBroadbandAPI2.Models.INETBILLDIMAPUR;
using SymBiosBroadbandAPI2.Models.MULTModel.APPLE_MULTILOCATIONS;
using SymBiosBroadbandAPI2.Models.SymBiosBroadband;
using SymBiosBroadbandAPI2.OTPService;
using SymBiosBroadbandAPI2.Repository;
using SymBiosBroadbandAPI2.Utility;
using System.Text.Json;


var builder = WebApplication.CreateBuilder(args);

Log.Logger = new LoggerConfiguration().MinimumLevel.Debug().WriteTo.File("Logs/log-.txt", rollingInterval: RollingInterval.Hour,
    rollOnFileSizeLimit : true,
    outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss} [{Level}] {Message}{NewLine}{Exception}")
    .CreateLogger();

builder.Host.UseSerilog();

builder.Services.AddDistributedMemoryCache();

builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.Converters.Add(new CustomDateTimeConverter());
});

builder.Services.AddHostedService<LogFileCustomNaming>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAnyOrigin",
        builder =>
        {
            builder.AllowAnyOrigin()
                       .AllowAnyMethod()
                       .AllowAnyHeader();
        });
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<JwtFilter>();
builder.Services.AddScoped<OtpService>();
builder.Services.AddScoped<SettingsReader>();
builder.Services.AddScoped<MessagingUtility>();
builder.Services.AddScoped<BillPayment>();
builder.Services.AddScoped<TwentyFourOnlineService>();
builder.Services.AddScoped<IUserService, IUserServiceImpl>();
builder.Services.AddScoped<IUnitOfWork,UnitOfWork>();
builder.Services.AddScoped<ConnectionStringResolver>();
builder.Services.AddScoped<IAuthService, IAuthServiceImpl>();
builder.Services.AddScoped<IAdminService, AdminService>();
builder.Services.AddScoped<IPaymentService, PaymentService>();
builder.Services.AddScoped<PushNotificationService>();
builder.Services.AddAuthentication();
builder.Services.AddHttpContextAccessor();

builder.Services.AddDbContext<ApplicationDBContext>(options =>
{
    // No need to set connection string here, it will be set in OnConfiguring
});
builder.Services.AddDbContext<SymBiosBroadbandBillsNotifierContext>(item => item.UseSqlServer(builder.Configuration.GetConnectionString("billNotiifier")));
builder.Services.AddDbContext<INETBILLDIMAPURContext>(item => item.UseSqlServer(builder.Configuration.GetConnectionString("DMP")));
builder.Services.AddDbContext<SYMBIOSBROADBANDContext>(item => item.UseSqlServer(builder.Configuration.GetConnectionString("SYMBIOSBROADBAND")));
builder.Services.AddDbContext<APPLE_MULTILOCATIONSContext>(item => item.UseSqlServer(builder.Configuration.GetConnectionString("MULT")));
builder.Services.AddHealthChecks()
    .AddAsyncCheck("INETBILLDIMAPUR", async () =>
    {
        return await CheckDatabaseConnectionAsync(builder.Configuration.GetConnectionString("DMP"));
    })
    .AddAsyncCheck("KOH", async () =>
    {
        return await CheckDatabaseConnectionAsync(builder.Configuration.GetConnectionString("KOH"));
    })
    .AddAsyncCheck("MULT", async () =>
    {
        return await CheckDatabaseConnectionAsync(builder.Configuration.GetConnectionString("MULT"));
    })
    .AddAsyncCheck("BILLNOTIFIER", async () =>
    {
        return await CheckDatabaseConnectionAsync(builder.Configuration.GetConnectionString("billNotiifier"));
    });

var app = builder.Build();
FirebaseInitializer.Initialize(app.Services.GetRequiredService<IWebHostEnvironment>());

//app.UseSwagger();
//app.UseSwaggerUI();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}
app.UseRouting();
app.UseCors("AllowAnyOrigin");

//app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

//app.UseEndpoints(endpoints =>
//{
//    endpoints.MapControllers();
//    endpoints.MapHealthChecks("/health", new HealthCheckOptions
//    {
//        ResponseWriter = async (context, report) =>
//        {
//            context.Response.ContentType = "application/json";

//            var result = JsonSerializer.Serialize(new
//            {
//                status = report.Status.ToString(),
//                checks = report.Entries.Select(entry => new
//                {
//                    name = entry.Key,
//                    status = entry.Value.Status.ToString(),
//                    exception = entry.Value.Exception?.Message,
//                    data = entry.Value.Data
//                })
//            });

//            await context.Response.WriteAsync(result);
//        }
//    });
//});

app.MapControllers();

app.MapHealthChecks("/health", new HealthCheckOptions
{
    ResponseWriter = async (context, report) =>
    {
        context.Response.ContentType = "application/json";

        var result = JsonSerializer.Serialize(new
        {
            status = report.Status.ToString(),
            checks = report.Entries.Select(entry => new
            {
                name = entry.Key,
                status = entry.Value.Status.ToString(),
                exception = entry.Value.Exception?.Message,
                data = entry.Value.Data
            })
        });

        await context.Response.WriteAsync(result);
    }
});


app.Run();



 static async Task<HealthCheckResult> CheckDatabaseConnectionAsync(string connectionString)
{
    try
    {
        using (var connection = new SqlConnection(connectionString))
        {
            await connection.OpenAsync();
        }
        return HealthCheckResult.Healthy("Database connection is OK", new Dictionary<string, object>
        {
            
        });
    }
    catch (Exception ex)
    {
        return HealthCheckResult.Unhealthy("Database connection failed", ex, new Dictionary<string, object>
        {
            
            { "Error", ex.Message }
        });
    }
}

