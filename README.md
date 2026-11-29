# Snowstorm.Snowmed.CSharp

A small .NET 10 minimal API that consumes a local Snowstorm server through a
generated C# client.

For details on the generated client for this API and how to regenerate it with
NSwag, see the [API client README](./Client/Snowstorm.Snowmed.Csharp.ApiClient/README.md).

## Screenshots from the Blazor App 

The Blazor App is using the Minimal API connecting to the Snowmed CT terminology server. The Minimal API is using the generated C# client to connect to the Snowstorm server. The Blazor App is using the Minimal API to get the data from the Snowstorm server.
The Minimal API is included in this server.

The Snowstorm server is running on port 8080 and the Minimal API is running on port 7130. The Blazor App is running on port 7139.
This solution provides YAML file to run the Snowstorm server via Docker. The Minimal API and Blazor App are running on the local machine.
Also the Snowstorm server can be run on any other machine and the Minimal API and Blazor App can be configured to connect to that server by changing the `client-settings.json` file in the Blazor App.

The Snowstorm server will be set up to also run on the Local machine in the default setup of the YAML file in the Server folder.

![Blazor App Screenshot](./Client/Snowstorm.Snowmed.Csharp.Client/Screenshots/image1.png)
![Blazor App Screenshot](./Client/Snowstorm.Snowmed.Csharp.Client/Screenshots/image2.png)
![Blazor App Screenshot](./Client/Snowstorm.Snowmed.Csharp.Client/Screenshots/image3.png)
![Blazor App Screenshot](./Client/Snowstorm.Snowmed.Csharp.Client/Screenshots/image4.png)
![Blazor App Screenshot](./Client/Snowstorm.Snowmed.Csharp.Client/Screenshots/image5.png)
![Blazor App Screenshot](./Client/Snowstorm.Snowmed.Csharp.Client/Screenshots/image6.png)

## Requirements

- .NET SDK 10
- Docker, to run the Snowstorm server

## Running the Snowstorm Snomed CT Terminology server

Start Snowstorm _Server_ from the `Server` directory:

```powershell
cd Server
docker compose up
```

This launches the Snowstorm server running at :
http://localhost:8080 

Note that Docker engine / service must be running for this to work.


## Running the Snowwstorm Snomed CT Terminology consumer client
In another terminal, run the consumer API client from the repository root:

```powershell
dotnet run --project Client\Snowstorm.Snowmed.Csharp.Client
```

The client is running at port 7130 over HTTPS and Swagger page here:

https://localhost:7130/swagger/index.html

The API uses the Snomed Ct server running `http://localhost:8080` for Snowstorm and searches the `MAIN`
branch by default. These settings are in
`Client\Snowstorm.Snowmed.Csharp.Client\appsettings.json`.

### Running the Blazor demo

The browser calls the consumer API, which in turn calls Snowstorm on port 8080.
The generated consumer API client does not call Snowstorm directly.

Start the consumer API with the HTTPS profile and then start the demo:

```powershell
dotnet run --project Client\Snowstorm.Snowmed.Csharp.Client --launch-profile https
```

In another terminal:

```powershell
dotnet run --project Client\Snowstorm.Snowmed.Csharp.DemoClient.Blazor --launch-profile https
```

Trust the ASP.NET Core development
certificate with `dotnet dev-certs https --trust` if needed. The demo reads its
consumer API URL from
[`client-settings.json`](./Client/Snowstorm.Snowmed.Csharp.DemoClient.Blazor/wwwroot/client-settings.json).
Set `Api:BaseUrl` to an absolute HTTP(S) URL ending in `/`. This file is public;
do not put secrets in it.

In development, the API permits browser requests from `http://localhost:5263`
and `https://localhost:7028`. For other deployments, configure
`Cors:AllowedOrigins` on the API with the exact browser origins, for example
using environment variables `Cors__AllowedOrigins__0` and
`Cors__AllowedOrigins__1`. No origins are allowed by default outside development.
CORS is enforced at the consumer API; server-to-server requests to Snowstorm do
not require CORS.

### Search concepts by name

```http
GET https://localhost:7139/api/concepts?term=diabetes
```

The response is a list of matching concept names and identifiers:

```json
[
  {
    "name": "Diabetes mellitus",
    "conceptId": "73211009"
  }
]
```

The `.http` file in the client project contains more example requests.

## Generated Snowstorm C# client using NSwag studio

1. Find the appropriate operation on the generated `ISnowstormClient` interface
   in `Snowstormclient.cs`. That client contains the Snowstorm API details; avoid
   duplicating its HTTP requests.
2. Add a route to the relevant endpoint mapping class (currently
   `ConceptEndpoints`). Call the generated client method there and map its result
   to a small response record for this API.
3. Keep reusable endpoint behavior in `IEndpointUtil` / `EndpointUtil`, rather
   than adding concept-specific logic there.
4. Add a request example to the `.http` file and an integration test in the
   separate test project, `Client\Snowstorm.Snowmed.Csharp.Client.Tests`.

## Generated Snowstorm client

`Snowstormclient.cs` was generated with
[NSwagStudio](https://github.com/RicoSuter/NSwag/wiki/NSwagStudio) from the
Snowstorm OpenAPI definition. Treat it as generated code; add consumer behavior
to the endpoint mappings rather than editing generated operations by hand.

## Generated client for this API itself

The Snowstorm client that was generated got all the functionality of Snowstorm Snomed CT. We have provided tailored consumer client in the  Snowstorm.Snowmed.Csharp.Client generated via `NSWag.MSbuild` inside the `Showstorm.Snowmed.Csharp.ApiClient`. 

The reusable C# client for this Minimal API is in
`Client\Snowstorm.Snowmed.Csharp.ApiClient`. It is generated from this API's
OpenAPI document and kept separate from the upstream Snowstorm client.

Start this API with the HTTPS launch profile:

```powershell
dotnet run --project Client\Snowstorm.Snowmed.Csharp.Client --launch-profile https
```

In another terminal, generate the client:

```powershell
dotnet msbuild Client\Snowstorm.Snowmed.Csharp.ApiClient\Snowstorm.Snowmed.Csharp.ApiClient.csproj /t:GenerateApiClient
```

The default document URL is `https://localhost:7130/openapi/v1.json`. Override
it with `/p:OpenApiUrl=...` when the API is hosted elsewhere. The generated
source is checked in, so building or consuming the API client library does not
require the API to be running.

To consume it from another .NET project, add a project reference and register
the generated client with an `HttpClient` configured for the API's base URL:

```powershell
dotnet add <consumer-project.csproj> reference Client\Snowstorm.Snowmed.Csharp.ApiClient\Snowstorm.Snowmed.Csharp.ApiClient.csproj
```

```csharp
builder.Services.AddHttpClient<ISnowstormApiClient, SnowstormApiClient>(client =>
{
    client.BaseAddress = new Uri("https://localhost:7130/");
});
```

The generated client exposes operations such as `SearchConceptsAsync` and
`GetConceptByIdAsync`.

## Tests

Integration tests call the running Snowstorm server. Start it by running
`docker compose up` from the `Server` directory, then run:

```powershell
dotnet test Client\Snowstorm.Snowmed.Csharp.Client\Snowstorm.Snowmed.Csharp.Client.slnx
```
