using System.Text;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.Identity.Web;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using UWContracts.Server.Data;
using MongoDB.Driver;
using UWContracts.Server.Helper;
using UWContracts.Server.Services;
using Microsoft.Identity.Web.UI;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configure authentication
builder.Services.AddAuthentication(OpenIdConnectDefaults.AuthenticationScheme)
    .AddMicrosoftIdentityWebApp(builder.Configuration.GetSection("AzureAd"))
    .EnableTokenAcquisitionToCallDownstreamApi()
    .AddInMemoryTokenCaches();

builder.Services.Configure<CookieAuthenticationOptions>(
    CookieAuthenticationDefaults.AuthenticationScheme,
    options =>
    {
        options.Events = new RejectSessionCookieWhenAccountNotInCacheEvents();
    }
);

// Configure CORS to allow all origins
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        builder => 
            builder.AllowAnyOrigin()
                   .AllowAnyHeader()
                   .AllowAnyMethod());
});

builder.Services.AddDbContext<FormsContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("RetentionData")));
builder.Services.AddIdentity<ApplicationUser, IdentityRole>()
    .AddEntityFrameworkStores<FormsContext>()
    .AddDefaultTokenProviders();

builder.Services.AddSingleton<IMongoClient, MongoClient>(sp =>
{
    var connectionString = builder.Configuration.GetConnectionString("MongoDbCBGChangeLogs");
    var mongoClientSettings = MongoClientSettings.FromConnectionString(connectionString);
    mongoClientSettings.MaxConnectionPoolSize = 500;
    mongoClientSettings.MinConnectionPoolSize = 50;
    return new MongoClient(mongoClientSettings);
});

builder.Services.AddScoped<MongoDbContext>();

var apiSettingsSection = builder.Configuration.GetSection("APISettings");
//builder.Services.Configure<APISettings>(apiSettingsSection);
//var apiSettings = apiSettingsSection.Get<APISettings>();
//var key = Encoding.ASCII.GetBytes(apiSettings.SecretKey);

builder.Services.AddLogging();

builder.Services.AddScoped<IDbInitializer, DbInitializer>();
builder.Services.AddScoped<IUWContractRecordRepository, UWContractRecordRepository>();
builder.Services.AddTransient<IUWContractRecordService, UWContractRecordService>();
builder.Services.AddScoped<IRetentionDataAccess, RetentionDataAccess>();
builder.Services.AddScoped<IJupiterDataAccess, JupiterDataAccess>();

builder.Services.AddControllers();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("AllowAll");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();