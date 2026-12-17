# Koonage API

.NET 10 minimal API with PostgreSQL. One folder per use case under `Features/`.

## Run it

From the repository root, create the two settings files (both are ignored by git):

```bash
cp .env.example .env
cp .env.development.example .env.development
```

Set a database password in both, a signing key of at least 32 characters in `JwtSettings__Secret`, and a password for the seed administrator.

| File | Read by | Holds |
|---|---|---|
| `.env` | Docker Compose | Database name, user, password and port |
| `.env.development` | The API | Connection string, signing key, seed administrator, web app address |

**Everything in Docker**

```bash
docker compose up --build
```

API docs: <http://localhost:8080/scalar/v1>

Before the API starts, the `migrate` service applies database migrations, seeds the roles and administrator, and exits. If it fails, the API does not start. To run it on its own:

```bash
docker compose run --rm --build migrate
```

**If a port is already in use**

Add any of these to `.env`, then start again:

```bash
POSTGRES_PORT=5433
API_PORT=8081
WEB_PORT=5174
```

The web app and API docs move to the new ports. If you run the API on your machine, also change the port in the connection string in `.env.development` to match `POSTGRES_PORT`.

**Database in Docker, API on your machine**

```bash
docker compose up -d db
dotnet run --project backend/Srmp.Api
```

The API prints its address on startup. Migrations and the seed administrator are applied automatically.

PostgreSQL keeps the password it was first created with. After changing it, recreate the volume with `docker compose down -v`, which deletes all data.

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
| GET | `/users/{id}` | Administrator |
| POST | `/requests` | Customer |
| GET | `/requests?search=&status=&category=&priority=&assigned_to=&sort_order=&page=&per_page=` | Signed in: own requests, or all for an administrator |
| GET | `/requests/{id}` | Owner or administrator |
| GET | `/requests/{id}/history` | Owner or administrator |
| PATCH | `/requests/{id}/assign` with `{ "assigneeId" }` | Administrator |
| PATCH | `/requests/{id}/status` with `{ "status", "note" }` | Administrator |
| GET | `/dashboard/summary` | Signed in, limited to the requests they can see |

A request starts as `Submitted`. Assigning it makes it `Assigned`, then `InProgress` and `Resolved`; a resolved request can go back to `InProgress`. Any other move returns 409. Status notes are visible to the customer.

Send the access token as `Authorization: Bearer <token>`. It lasts 15 minutes; refresh tokens last 7 days and work once.

Responses are wrapped as `{ statusCode, success, message, data }`. Validation errors add `errors`.

Password reset links are written to the API log in Development. No email provider is configured.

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
