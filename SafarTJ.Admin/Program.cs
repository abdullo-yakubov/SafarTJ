using ApexCharts;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using MudBlazor.Services;
using SafarTJ.Admin;
using SafarTJ.Admin.Services;
using SafarTJ.Admin.Services.Http;
using SafarTJ.Admin.Services.Interfaces;
using SafarTJ.Admin.Shared.Handlers;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// Configuration
var apiSettings = builder.Configuration.GetSection("ApiSettings");
var baseUrl = apiSettings["BaseUrl"] ?? "http://localhost:5000/api/v1";

// Core services
builder.Services.AddMudServices();
builder.Services.AddApexCharts();
builder.Services.AddAuthorizationCore();

// Token storage & auth state
builder.Services.AddScoped<ITokenStorageService, TokenStorageService>();
builder.Services.AddScoped<AdminAuthStateProvider>();
builder.Services.AddScoped<AuthenticationStateProvider>(sp => sp.GetRequiredService<AdminAuthStateProvider>());

// HTTP message handler (attaches JWT to every request)
builder.Services.AddScoped<AuthorizationMessageHandler>();

// Named HttpClient — base URL from appsettings.json
builder.Services.AddHttpClient("SafarTJApi", client =>
{
    client.BaseAddress = new Uri(baseUrl);
}).AddHttpMessageHandler<AuthorizationMessageHandler>();

// Resolve default HttpClient from the named factory
builder.Services.AddScoped(sp =>
    sp.GetRequiredService<IHttpClientFactory>().CreateClient("SafarTJApi"));

// Real HTTP API services (connected to ASP.NET Core backend)
builder.Services.AddScoped<IAuthApiService, HttpAuthApiService>();
builder.Services.AddScoped<IUsersApiService, HttpUsersApiService>();
builder.Services.AddScoped<IPropertiesApiService, HttpPropertiesApiService>();
builder.Services.AddScoped<IToursApiService, HttpToursApiService>();
builder.Services.AddScoped<IBookingsApiService, HttpBookingsApiService>();
builder.Services.AddScoped<IPaymentsApiService, HttpPaymentsApiService>();
builder.Services.AddScoped<IReviewsApiService, HttpReviewsApiService>();
builder.Services.AddScoped<IGbaoApiService, HttpGbaoApiService>();
builder.Services.AddScoped<IRoutesApiService, HttpRoutesApiService>();
builder.Services.AddScoped<ISettingsApiService, HttpSettingsApiService>();
builder.Services.AddScoped<IAuditLogApiService, HttpAuditLogApiService>();

await builder.Build().RunAsync();
