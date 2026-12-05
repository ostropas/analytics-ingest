# Analytics Ingest

An ASP.NET Core service that receives analytics events from game clients and **Adjust** callbacks over HTTP and stores them in **ClickHouse**.

Requests never wait for the database: events are put into in-memory buffers and a background service writes them to ClickHouse in batches. The hot path reuses arrays from pools, so handling an event allocates very little.

## API

All endpoints except `/adjust/*` require the `X-API-KEY` header (see [Configuration](#configuration)).

| Method | Path | Purpose |
|---|---|---|
| `POST` | `/addEvent` | Store one event |
| `POST` | `/addEvents` | Store a batch of events (`{ "events": [ ... ] }`) |
| `GET` | `/adjust/{type}` | Adjust callback; stored as an event named `adjust_{type}` |

### Events

```bash
curl -X POST http://localhost:5239/addEvent \
  -H "X-API-KEY: <api-key>" \
  -H "Content-Type: application/json" \
  -d '{
    "user_id": "ae2e789b-3a50-4ed5-9afd-0f308c639910",
    "app_version": "1.0.0",
    "event_name": "level_complete",
    "user_timestamp": "2024-10-01T12:00:00Z",
    "parameters": { "level": 12, "duration": 48.5, "first_try": true, "mode": "story" }
  }'
```

`user_id` (a GUID), `app_version` and `event_name` are required. `parameters` is an optional flat object; each value is stored in the table that matches its type:

| JSON value | Stored as | Table |
|---|---|---|
| Whole number that fits 32 bits | `Int32` | `analytics_int_parameters` |
| Any other number | `Float64` | `analytics_double_parameters` |
| `true` / `false` | `Bool` | `analytics_bool_parameters` |
| String with an ISO 8601 date | `DateTime` | `analytics_datetime_parameters` |
| String with a GUID | `UUID` | `analytics_guid_parameters` |
| Any other string | `String` | `analytics_string_parameters` |

A stored request returns `200` with `{ "status": "OK" }`. A request that cannot be parsed or fails validation returns `400` with `{ "error": "..." }`, and a missing or wrong key returns `401`. A batch is validated as a whole: if one event is invalid, none are stored.

### Adjust callbacks

`GET /adjust/{type}` takes its data from the query string. `user_id` and `app_version` fill the event's own columns; every other query parameter becomes an event parameter, typed by what its value parses as (integer, number, boolean, date, GUID, otherwise string; `app_id` is always a string). A callback without a valid `user_id` or without `app_version` is still stored, and the problem is written to the log.

These endpoints skip the API-key check, because Adjust cannot send a custom header.

## Architecture

```mermaid
flowchart LR
    CLIENT["Game clients"] -->|"POST /addEvent(s)"| API["Minimal API<br/>(API key, validation)"]
    ADJUST["Adjust"] -->|"GET /adjust/{type}"| API
    API --> PRES["AnalyticsPresenter<br/>(typed parameters)"]
    PRES --> BUF["In-memory buffers<br/>(one per table)"]
    BUF --> FLUSH["AnalyticsEventBufferService<br/>(background flush)"]
    FLUSH -->|"bulk insert"| DB[("ClickHouse")]
```

- **Presenter** (`Presentation/`): validates a request and turns it into one event row plus parameter rows, split by value type.
- **Buffers** (`Model/`): one `BufferObject<T>` per table, kept in a singleton cache. `AnalyticsModel` appends rows to them.
- **Flush** (`AnalyticsEventBufferService`): a hosted service that waits `BufferAwaitSeconds`, or until `BufferMaxSize` events are buffered, then drains all seven buffers and inserts them in parallel with `ClickHouseBulkCopy`.
- **Pools** (`Model/Pool/`): row arrays and batch arrays are rented and returned after the insert.
- **Schema**: an event row in `analytics_events` and one table per parameter type, joined by `AnalyticsEventId` (see [TableStructure.sql](TableStructure.sql)).

The service also logs the number of requests per minute.

## Getting started

### Run with Docker Compose

Prerequisite: Docker with Compose.

```bash
cp .env.example .env
```

Fill in `CLICKHOUSE_PASSWORD` and `API_KEY` in `.env` (the file is git-ignored; `openssl rand -hex 32` generates a value). Compose refuses to start while either is empty.

`compose.yaml` runs the `pasmen/analyticsserver:latest` image. To run the code from this checkout instead of the published image, build it under the same tag first:

```bash
docker build -t pasmen/analyticsserver:latest .
```

Start ClickHouse and the server:

```bash
docker compose up -d
```

Create the tables once (they are not created automatically):

```bash
docker compose exec -T database sh -c 'clickhouse-client --password "$CLICKHOUSE_PASSWORD" --multiquery' < TableStructure.sql
```

The API is now on `http://localhost:5239`. ClickHouse is published on `127.0.0.1` only (HTTP `8123`, native `9000`).

### Run from source

Prerequisites: [.NET 9 SDK](https://dotnet.microsoft.com/download) and a ClickHouse server with the tables from `TableStructure.sql` (the `database` service from `compose.yaml` works).

```bash
export DB_CONNECTION_STRING="Host=localhost;Protocol=http;Port=8123;Database=default;User=default;Password=<password>"
dotnet run
```

The server listens on `http://localhost:5239`. In the `Development` environment the OpenAPI document is served at `/openapi/v1.json`, and the API-key check is off unless a key is configured. [AnalyticsServer.http](AnalyticsServer.http) has ready-made requests for every endpoint; it reads `ApiKey` from a git-ignored `http-client.private.env.json`.

### Configuration

| Setting | Environment variable | `appsettings.json` key | Default |
|---|---|---|---|
| ClickHouse connection string | `DB_CONNECTION_STRING` | `ConnectionStrings:ClickHouse` | none |
| API key expected in `X-API-KEY` | `API_KEY` | `ApiKey` | none |
| Longest time events wait in memory, seconds | | `BufferAwaitSeconds` | `5` |
| Buffered events that trigger an early flush | | `BufferMaxSize` | `2000` |

The environment variable wins when both are set. Outside `Development` the server refuses to start without an API key.

## Project structure

```
Program.cs         Composition root, middleware and endpoints
Presentation/      Request validation and conversion to rows
Model/             Buffers, flush service, pools, request counter
Repository/        ClickHouse bulk inserts and row types
Request/           Request DTOs
Response/          Response DTOs
Caching/           Singleton store for the buffers
TableStructure.sql ClickHouse schema
compose.yaml       Server and ClickHouse for local or single-host runs
```

## CI

- **Azure Pipelines** ([azure-pipelines.yml](azure-pipelines.yml)): builds the Docker image on every push to `main` and pushes it as `pasmen/analyticsserver`.
- **AI code review** ([.github/workflows/ai-review.yml](.github/workflows/ai-review.yml)): on every pull request, sends the diff to the Gemini API and posts one comment with a summary, problems by severity and a merge verdict. Later pushes update the same comment and report which earlier problems were fixed. It needs the `GEMINI_API_KEY` repository secret. Optional repository variables: `GEMINI_MODEL`, `GEMINI_FALLBACK_MODELS`, and `AI_REVIEW_BLOCKING` (`true` fails the check when the verdict is "changes required").

## Known limitations

- Buffered events exist only in memory. Events that have not been flushed yet are lost when the process stops, and a batch whose insert fails is logged and dropped, not retried.
- The schema is applied by hand from `TableStructure.sql`; there are no migrations.
- `/adjust/*` is not authenticated.
- There are no automated tests yet.
