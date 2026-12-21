using Microsoft.AspNetCore.Components.Authorization;
using MudBlazor.Services;
using WEB.Auth;
using WEB.Components;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var apiBaseUrl = builder.Configuration["ApiSettings:BaseUrl"]
    ?? throw new InvalidOperationException("ApiSettings:BaseUrl is missing.");
var apiBaseUri = new Uri(apiBaseUrl);

builder.Services.AddHttpClient("ApiBase", client =>
{
    client.BaseAddress = apiBaseUri;
})
.ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
{
    UseCookies = false
});

builder.Services.AddScoped(_ => new ApiCookieStore(apiBaseUri));

builder.Services.AddScoped(sp =>
{
    var handlerFactory = sp.GetRequiredService<IHttpMessageHandlerFactory>();
    var cookieStore = sp.GetRequiredService<ApiCookieStore>();

    var cookieHandler = new CookieHandler(cookieStore)
    {
        InnerHandler = handlerFactory.CreateHandler("ApiBase")
    };

    return new HttpClient(cookieHandler, disposeHandler: false)
    {
        BaseAddress = apiBaseUri
    };
});

builder.Services.AddAuthorizationCore();
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddScoped<ApiAuthenticationStateProvider>();
builder.Services.AddScoped<AuthenticationStateProvider>(sp =>
    sp.GetRequiredService<ApiAuthenticationStateProvider>());

builder.Services.AddMudServices();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
