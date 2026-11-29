# Snowstorm client API

This .NET API connects to the local Snowstorm server. See the
[repository README](../../README.md) for server setup.

## Local HTTPS setup

Remember that running `dotnet dev-certs` will be set up for your user, so start up Visual Studio
as your user (not as admin, if it maps to other user).

Run these commands as the Windows user who starts Visual Studio:

```powershell
dotnet dev-certs https --check --trust
```

If no trusted certificate is found, create and trust a .NET development
certificate:

```powershell
dotnet dev-certs https --trust
```

Approve the Windows trust prompt, then run the check again. Trusting the
certificate changes the current user's certificate store; it is not limited to
this project. Do not commit certificate files or private keys.

## Run in Visual Studio

Start the Snowstorm server as described in the repository README. Set this
project as the startup project, select the **https** launch profile, and run or
debug it. The browser opens
[Swagger UI](https://localhost:7130/swagger/index.html).

Chrome uses the Windows certificate trust store. Run Visual Studio and Chrome
under the same Windows account so the API uses that account's development
certificate and Chrome can trust it. If Chrome reports an untrusted certificate,
stop the API, check trust for that account, and restart the API. If the error
persists, check whether the server is configured to use another certificate.
Avoid bypassing certificate warnings.


## Run in Docker
It is possible to run the Minimal Api with Docker.

To rebuild the image for the Minimal API, run :

```powershell
`docker compose up --build -d
```




