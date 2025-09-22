using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.Identity.Web;
using MudBlazor.Services;
using UWContractManager.Components;
using UWContractManager.Components.Extensions;
using UWContractManager.Components.Helpers;
using Microsoft.Identity.Web.UI;
using UWContracts.Client.Components;

var builder = WebApplication.CreateBuilder(args);

// Register HttpClient
builder.Services.AddHttpClient();

// Configure authentication
builder.Services.AddAuthentication(OpenIdConnectDefaults.AuthenticationScheme)
  .AddMicrosoftIdentityWebApp(builder.Configuration.GetSection("AzureAd"))
  .EnableTokenAcquisitionToCallDownstreamApi()
  .AddInMemoryTokenCaches();

builder.Services.Configure<CookieAuthenticationOptions>(
  CookieAuthenticationDefaults.AuthenticationScheme,
  options => { options.Events = new RejectSessionCookieWhenAccountNotInCacheEvents(); }
);

// Add controllers with views and Microsoft Identity UI
builder.Services.AddControllersWithViews().AddMicrosoftIdentityUI();

// Configure authorization
builder.Services.AddAuthorization(options =>
{
  // By default, all incoming requests will be authorized according to the default policy
  options.FallbackPolicy = options.DefaultPolicy;
});

// Register custom services
builder.Services.AddServices();
builder.Services.AddMicrosoftGraph(builder.Configuration);
builder.Services.AddViewModels();

// Add services to the container
builder.Services.AddRazorComponents()
  .AddInteractiveServerComponents();

var app = builder.Build();

// Configure the HTTP request pipeline
if (!app.Environment.IsDevelopment())
{
  app.UseExceptionHandler("/Error", createScopeForErrors: true);
  // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
  app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.UseAntiforgery();

app.MapRazorComponents<App>()
  .AddInteractiveServerRenderMode();

app.Run();
