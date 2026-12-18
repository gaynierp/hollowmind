# Hollowmind

Hollowmind is a browser based RPG with a JavaScript canvas client and an ASP.NET Core game API.

## Repository layout

- `Client/` contains the browser client, styles, scripts, and game art.
- `Server/WebRPG.Api/` contains the ASP.NET Core API.
- `WebRPG.sln` opens the API project in Visual Studio or the .NET CLI.

The source directories are the canonical copies of the project files. Build output, archives, and local editor files are excluded from version control.

## Run the API

Install the .NET 10 SDK, then run:

```powershell
dotnet run --project Server/WebRPG.Api/WebRPG.Api.csproj
```

The API provides game start, state, action, and reset endpoints under `/api/game`. In development, its OpenAPI document is available from the running app.

## Run the client

Serve the `Client/` directory with any static web server and open its `index.html`. The client currently calls the deployed API URL defined near the top of `Client/scripts/script.js`.
