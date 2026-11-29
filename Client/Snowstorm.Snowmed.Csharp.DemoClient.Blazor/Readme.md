

## Running the Blazor demo

Please note that Snowstorm must be running on the local server as set up inside `client-settings.json` 

### Getting the Snomed Snowstorm server running locally
The expected url is : 

http://localhost:8080

The easiest way of getting it started correct is to head over to the Server folder in the parent directory and run the following command in a terminal:
```bash
docker compose up
```

### Getting the client with the Minimal API also running
It is another client in this solution,but is actually a minimal API providing adapter methods to the Snowstorm server. 

It must also be running. So right click the `Snowstorm.Snowmed.Csharp.Client` project and select `Debug` -> `Start without debugging` or `Start new instance`.

Please note that `dotnet dev-certs` must be set up,so check out the `Readme.md` file in that project to get started.

