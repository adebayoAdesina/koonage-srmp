# Koonage API

.NET 10 minimal API with PostgreSQL. One folder per use case under `Features/`.

## Settings files

Both live in the repository root and are ignored by git. The `.example` versions are templates: copy each one and fill it in. If a template is missing, create the file with the contents below.

| File | Read by | Needed |
|---|---|---|
| `.env` | Docker Compose | Only with Docker |
| `.env.development` | The API | Always |

`.env`

```bash
POSTGRES_DB=srmp_db
POSTGRES_USER=postgres
POSTGRES_PASSWORD=change-me
POSTGRES_PORT=5432
```

`.env.development`

```bash
ASPNETCORE_ENVIRONMENT=Development

# Docker Compose overrides this one
DatabaseSettings__ConnectionString=Host=localhost;Port=5432;Database=srmp_db;Username=postgres;Password=change-me

# at least 32 characters, or the API will not start
JwtSettings__Secret=

ClientSettings__BaseUrl=http://localhost:5173

# the administrator created on startup; skipped while the password is empty
SeedAdmin__Email=admin@koonage.local
SeedAdmin__Password=
```

The administrator password needs 8 or more characters with upper, lower, number and symbol.

## Run with Docker

```bash
docker compose up --build
```

API docs: <http://localhost:8080/scalar/v1>

Before the API starts, the `migrate` service applies database migrations, seeds the roles and administrator, and exits. If it fails, the API does not start. To run it on its own:

```bash
docker compose run --rm --build migrate
```

PostgreSQL keeps the password it was first created with. After changing it, recreate the volume with `docker compose down -v`, which deletes all data.

## Run without Docker

You need the .NET 10 SDK and PostgreSQL 17.

1. Start PostgreSQL. The user in the connection string must be allowed to create the database, or create `srmp_db` yourself first.
2. Fill in `.env.development`. `.env` is not needed.
3. From the repository root:

```bash
dotnet run --project backend/Srmp.Api --urls http://localhost:8080
```

Migrations, roles and the administrator are applied on startup. API docs: <http://localhost:8080/scalar/v1>

To run only the database in Docker, use `docker compose up -d db` for step 1.

## If a port is already in use

With Docker, add any of these to `.env`, then start again:

```bash
POSTGRES_PORT=5433
API_PORT=8081
WEB_PORT=5174
```

The web app and API docs move to the new ports. Without Docker, pass another address to `--urls` and set the frontend's `API_PROXY_TARGET` to match. If the database port changes, update the connection string.

## Endpoints

All routes start with `/api/v1`.

| Method | Route | Who |
|---|---|---|
| POST | `/auth/register` | Anyone (creates a Customer) |
| POST | `/auth/login` | Anyone |
| POST | `/auth/refresh-token` | Anyone with a token pair |
| POST | `/auth/logout` | Signed in |
| POST | `/auth/forgot-password` | Anyone |
| POST | `/auth/reset-password` | Anyone with a reset link |
| GET | `/users/me` | Signed in |
| PUT | `/users/me` | Signed in |
| GET | `/users?search=&role=&sort_order=&page=&per_page=` | Administrator |
| GET | `/users/team` | Administrator: each administrator with open and resolved counts |
| GET | `/users/{id}` | Administrator |
| POST | `/requests` | Customer |
| GET | `/requests/mine` | Customer: own requests |
| GET | `/requests` | Administrator: all requests |
| GET | `/requests/{id}` | Owner or administrator |
| GET | `/requests/{id}/history` | Owner or administrator |
| PATCH | `/requests/{id}/assign` with `{ "assigneeId" }` | Administrator |
| PATCH | `/requests/{id}/status` with `{ "status", "note" }` | Administrator |
| GET | `/dashboard/summary` | Signed in, limited to the requests they can see |

Both list endpoints accept `search` (ID, title or description), `status`, `open`, `category`, `priority`, `assigned_to`, `unassigned`, `sort_order`, `page` and `per_page`.

The summary returns counts by status and category, the unassigned count, the latest status changes and, for administrators, workload per assignee.

A request starts as `Submitted`. Assigning it makes it `Assigned`, then `InProgress` and `Resolved`; a resolved request can go back to `InProgress`. Any other move returns 409. Status notes are visible to the customer.

Send the access token as `Authorization: Bearer <token>`. It lasts 15 minutes; refresh tokens last 7 days and work once.

Responses are wrapped as `{ statusCode, success, message, data }`. Validation errors add `errors`.

In Development, a password can be reset by email address alone (`ClientSettings:AllowPasswordResetWithoutEmail`). Elsewhere the API sends a reset link, but no email provider is configured yet.

## Tests

Docker must be running; the tests start their own PostgreSQL container.

```bash
dotnet test backend/Srmp.slnx
```

## Migrations

```bash
cd backend/Srmp.Api
dotnet ef migrations add <Name> --output-dir Data/Migrations
```

## Layout

```text
Srmp.Api/
  Features/<Area>/<UseCase>/   endpoint, command or query, handler, validator
  Features/<Area>/Repository/  the database access for that area
  Authorization/               roles, permissions and policies
  Common/                      behaviors, errors, response models, shared services
  Configurations/              typed settings
  Data/                        DbContext, table mappings, migrations, seeder
  Entities/  Enums/  Extensions/
Srmp.Tests/                    integration tests
```
