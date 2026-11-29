using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Snowstorm.Snowmed.Csharp.ApiClient;
using Snowstorm.Snowmed.Csharp.DemoClient.Blazor;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

using var settingsClient = new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) };
var settingsBytes = await settingsClient.GetByteArrayAsync("client-settings.json");
using var settingsStream = new MemoryStream(settingsBytes);
builder.Configuration.AddJsonStream(settingsStream);

var apiBaseUrl = builder.Configuration["Api:BaseUrl"];
if (!Uri.TryCreate(apiBaseUrl, UriKind.Absolute, out var apiUri)
    || (apiUri.Scheme != Uri.UriSchemeHttp && apiUri.Scheme != Uri.UriSchemeHttps)
    || !apiUri.AbsolutePath.EndsWith('/')
    || !string.IsNullOrEmpty(apiUri.Query)
    || !string.IsNullOrEmpty(apiUri.Fragment)
    || !string.IsNullOrEmpty(apiUri.UserInfo))
{
    throw new InvalidOperationException("Api:BaseUrl must be an absolute HTTP(S) URL ending in '/', without credentials, a query, or a fragment.");
}

builder.Services.AddScoped(sp => new SnowstormApiClient(new HttpClient { BaseAddress = apiUri }));

await builder.Build().RunAsync();
