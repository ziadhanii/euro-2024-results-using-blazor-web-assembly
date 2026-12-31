# EURO 2024 Results
**Live:** https://eruo-blazor.runasp.net/


A small full-stack demo: a Blazor WebAssembly page that shows UEFA EURO 2024 standings and the day's matches, and a thin ASP.NET Core API that fetches that data from [football-data.org](https://www.football-data.org/) so the browser never holds the API key.

## How it fits together

- `EURO-Results-API` talks to football-data.org with an `X-Auth-Token` header built from the `FootballDataApiKey` setting, and re-serves the JSON.
- `EURO-Results-Blazor` is the WebAssembly client. It reads its API address from `wwwroot/appsettings.json` under `ApiBaseUrl`, so the same build can point at the deployed API or at the API inside the container stack.

## Endpoints

| Method | Route | What it returns |
| --- | --- | --- |
| GET | `/Euro/standings` | The EURO 2024 group standings |
| GET | `/Euro/matches?dateFrom=&dateTo=` | Matches in a date range, today by default |
| GET | `/Euro/matches/today` | Today's matches |

The API serves its Swagger UI at `/` and the document at `/swagger/v1/swagger.json`.

## Run it with Docker

```bash
docker compose up --build
```

Then open http://localhost:8080 for the site and http://localhost:8081 for the API's Swagger UI. Nothing else needs to be installed.

What the stack does: `web` serves the published Blazor files through nginx and forwards `/Euro/` to the `api` service, which runs on the ASP.NET runtime as a non-root user. The Blazor app is built with `ApiBaseUrl` set to `/Euro`, so it uses that local API.

Live football data needs a key from football-data.org. Pass it in the environment, never in the repo:

```bash
FOOTBALLDATA_API_KEY=your-key docker compose up --build
```

Without a key the site still loads and the API still answers; the upstream calls come back as an error because football-data.org rejects the empty token.

## Run it without Docker

You need the .NET SDK and, for live data, the same key.

```bash
# terminal 1 - the API on its own port
cd EURO-Results-API
FootballDataApiKey=your-key dotnet run

# terminal 2 - the Blazor client
cd EURO-Results-Blazor
dotnet run
```

If you are not using Docker, point `EURO-Results-Blazor/wwwroot/appsettings.json` at the API you are running (for example `http://localhost:5000/Euro`).

## Built with

- ASP.NET Core Web API, with Swagger through Swashbuckle
- Blazor WebAssembly
- football-data.org as the data source
- Docker: a multi-stage build per project, nginx serving the static client as a non-root user
