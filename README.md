# Koonage Service Request Management Platform

Customers submit service requests and follow their progress. Administrators assign, track and resolve them, and every status change is kept in the request's history.

Built for the [Koonage technical challenge](docs/00-technical-challenge.md).

| Role | Can |
|---|---|
| Customer | Register, submit requests, see only their own, follow the status history |
| Administrator | See all requests, assign them, change status, see the team and dashboard |

## Contents

- [Settings files](#settings-files)
- [Run with Docker](#run-with-docker)
- [Run without Docker](#run-without-docker)
- [Architecture](#architecture)
- [Data model (ERD)](#data-model-erd)
- [Decisions and trade-offs](#decisions-and-trade-offs)
- [Security](#security)
- [Scalability](#scalability)
- [Production readiness](#production-readiness)
- [Testing](#testing)

More detail: [backend/README.md](backend/README.md) (endpoints, settings, migrations), [frontend/README.md](frontend/README.md) and the [AI usage log](docs/ai-usage.md).

## Settings files

Both go in this folder and are ignored by git, so create them before the first run.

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

# used without Docker; Docker Compose overrides it
DatabaseSettings__ConnectionString=Host=localhost;Port=5432;Database=srmp_db;Username=postgres;Password=change-me

# fill in: at least 32 characters, or the API will not start
JwtSettings__Secret=

ClientSettings__BaseUrl=http://localhost:5173

# the administrator created on startup
SeedAdmin__Email=admin@koonage.local
# fill in: 8+ characters with upper, lower, number and symbol; no administrator is created while empty
SeedAdmin__Password=
```

## Run with Docker

1. Create both [settings files](#settings-files).
2. Start everything:

```bash
docker compose up --build
```

| What | Address |
|---|---|
| Web app | <http://localhost:5173> |
| API documentation | <http://localhost:8080/scalar/v1> |

Database migrations and the first administrator are applied on startup. Sign in as that administrator with `SeedAdmin__Email` and `SeedAdmin__Password`; registration in the web app creates customers.

If a port is taken, or after changing frontend dependencies, see [backend/README.md](backend/README.md#if-a-port-is-already-in-use) or run `docker compose up --build -V`.

## Run without Docker

You need the .NET 10 SDK, Node.js 22 and PostgreSQL 17.

1. Create `.env.development` ([settings files](#settings-files)) and point its connection string at your PostgreSQL. `.env` is not needed. The database is created on first start.
2. Start the API from this folder:

```bash
dotnet run --project backend/Srmp.Api --urls http://localhost:8080
```

3. In a second terminal, start the web app:

```bash
cd frontend
npm ci
npm run dev
```

Open <http://localhost:5173>.

## Architecture

```mermaid
flowchart LR
  B[Browser: React app] -- "/api/v1, Bearer token" --> P[Vite or nginx proxy]
  P --> A[.NET 10 API]
  A --> D[(PostgreSQL)]
  M[migrate job] -- migrations and seed --> D
```

The browser talks to one origin, and the proxy forwards `/api` to the API.

**Backend** (`backend/Srmp.Api`): one folder per use case, grouped by feature.

```text
HTTP request
  -> endpoint (Carter): authentication and role or permission policy
  -> command or query (Cortex.Mediator)
  -> validation step (FluentValidation)
  -> handler
  -> repository (EF Core)
  -> PostgreSQL
```

| Feature | Use cases |
|---|---|
| Auth | Register, login, refresh token, logout, forgot and reset password |
| Users | Current user, update name, list, read, team |
| ServiceRequests | Create, list all, list own, read, assign, change status |
| RequestStatusHistories | Read a request's history |
| Dashboard | Summary |

The status rules live in the `ServiceRequest` entity, so no handler can change a status without writing history.

```mermaid
stateDiagram-v2
  [*] --> Submitted
  Submitted --> Assigned : assign
  Assigned --> InProgress
  InProgress --> Resolved
  Resolved --> InProgress : reopen
```

Any other move is refused with 409.

**Frontend** (`frontend/src`): React with TypeScript. Server calls are Redux Toolkit thunks over one axios client, forms use Formik and Yup, and code is grouped by feature.

## Data model (ERD)

```mermaid
erDiagram
  USER ||--o{ SERVICE_REQUEST : submits
  USER |o--o{ SERVICE_REQUEST : "is assigned"
  SERVICE_REQUEST ||--|{ REQUEST_STATUS_HISTORY : records
  USER ||--o{ REQUEST_STATUS_HISTORY : changes
  USER ||--o{ USER_ROLE : has
  ROLE ||--o{ USER_ROLE : grants

  USER {
    string Id PK
    string Email UK
    string FirstName
    string LastName
    string PasswordHash
    string RefreshTokenHash "nullable"
    datetime RefreshTokenExpiresAt "nullable"
    datetime CreatedAt
  }
  ROLE {
    string Id PK
    string Name UK
  }
  USER_ROLE {
    string UserId PK, FK
    string RoleId PK, FK
  }
  SERVICE_REQUEST {
    string Id PK "ULID"
    string Title "max 120"
    string Description "max 4000"
    string Category
    string Priority
    string Status
    string CustomerId FK
    string AssignedToId FK "nullable"
    datetime CreatedAt
    datetime UpdatedAt "nullable"
    uint xmin "concurrency check"
  }
  REQUEST_STATUS_HISTORY {
    string Id PK "ULID"
    string ServiceRequestId FK
    string Status
    string ChangedById FK
    string ChangedByName
    datetime ChangedAt
    string Note "nullable, max 500"
  }
```

- Users and roles are ASP.NET Identity's tables; only the columns that matter here are shown.
- A customer with requests cannot be deleted. Removing an assignee leaves their requests unassigned. History is deleted with its request.
- `ChangedByName` is copied on purpose, so history keeps the name used at the time.
- Category, priority and status are stored as text, so the data is readable and reordering an enum is harmless.
- Indexed for the common queries: customer, assignee, status and creation date.

## Decisions and trade-offs

| Decision | Why | Cost |
|---|---|---|
| One folder per use case, with mediator and validation step | Each change stays in one place | More files than plain controllers |
| A repository per feature | Database access is in one place per feature | An extra layer; the Auth one only wraps ASP.NET Identity |
| JWT access token and rotating refresh token | Works for web and other clients, with no CSRF exposure | Scripts on the page can read the tokens |
| Ownership filtered inside the query | Another customer's request is simply not found | The scope must be passed to each read |
| Separate list endpoints for customers and administrators | Each route has one access rule | Two endpoints to maintain |
| The web app loads all pages of requests and filters in the browser | Simple and instant for small volumes | Does not scale; see below |
| PostgreSQL | Free, reliable, and `xmin` gives a concurrency check | A database server to run |

## Security

**In place**

- Passwords are hashed by ASP.NET Identity and must be 8 or more characters with upper, lower, number and symbol.
- Accounts lock after repeated wrong passwords. Sign-in endpoints allow 10 requests a minute, other requests 100.
- Access tokens last 15 minutes. Refresh tokens last 7 days, work once and are stored hashed.
- Every endpoint checks the role or permission on the server. Registration always creates a customer.
- Input is validated on the server, queries are parameterised by EF Core, and search wildcards are escaped.
- Unexpected errors return a general message; details go to the log.
- Secrets come from environment variables or ignored files, and none are committed.

**Known gaps**

- **Password reset without email:** in Development, anyone who knows an email address can set a new password for it, including an administrator's. It is controlled by `ClientSettings:AllowPasswordResetWithoutEmail`, which is off outside Development. Never deploy with `ASPNETCORE_ENVIRONMENT=Development`.
- **Shared rate limit behind a proxy:** the API does not read the forwarded client address, so web users share one sign-in limit.
- Tokens are kept in `sessionStorage`. An httpOnly cookie with CSRF protection would hide them from scripts.
- Registration and lockout messages can reveal whether an email has an account.
- HTTPS is expected to be handled in front of the app, and the API documentation is public in every environment.

## Scalability

The API keeps no session in memory, so more instances can run behind a load balancer. Before doing that:

| Limit today | Change |
|---|---|
| Rate limit counts are per instance | Move them to a shared store such as Redis |
| Password reset keys are per container | Persist the Data Protection keys |
| The web app loads every request | Use the API's paging, search and filters from the screens |
| Search uses `ILIKE` on title and description | Add a trigram or full-text index |
| The dashboard counts on every visit | Cache the summary for a short time |
| Each API instance applies migrations on start | Keep only the `migrate` job |

## Production readiness

Done: database migrations, a separate migration job, structured logging, a consistent error shape, a concurrency check on requests and integration tests.

Still needed:

- [ ] Set `ASPNETCORE_ENVIRONMENT=Production` and supply secrets from the host's secret store
- [ ] Connect an email provider for reset links
- [ ] Serve the built web app with nginx (the `prod` stage of `frontend/Dockerfile`); Compose runs the development server
- [ ] Terminate HTTPS and read forwarded headers from the trusted proxy
- [ ] Health checks, monitoring and alerts
- [ ] Database backups and a tested restore
- [ ] A CI pipeline that builds and tests every change
- [ ] Frontend tests

## Testing

```bash
dotnet test backend/Srmp.slnx
```

Integration tests run the real API against a temporary PostgreSQL container, so Docker must be running. They cover registration and sign-in, token rotation, password reset, role and ownership rules, the status workflow, search and filtering, and the dashboard.

The frontend has no automated tests. `npm run build` type-checks it.

### Load testing

[load-test.js](load-test.js) uses [k6](https://k6.io) to send 100,000 requests from 100 virtual users signed in as 50 customers: 60% list their requests, 30% load the dashboard and 10% create a request.

Create both [settings files](#settings-files) first, then run these from this folder with Docker running:

```bash
# 1. start a separate API with its own empty database, on port 8180
docker compose -p srmp-load -f docker-compose.yml -f docker-compose.load.yml up -d --build api

# 2. run the test
k6 run load-test.js

# 3. remove it, including the test data
docker compose -p srmp-load -f docker-compose.yml -f docker-compose.load.yml down -v
```

[docker-compose.load.yml](docker-compose.load.yml) raises the rate limits for this stack only, because all the traffic comes from one machine.

For a quick trial, use `k6 run -e TOTAL=1000 -e VUS=10 load-test.js`.

**Result on 17 December 2026**, on a development laptop with the API in Development mode: all 100,000 requests succeeded in 6 minutes 6 seconds, about 260 per second. The average response took 366 ms and 95% finished within 766 ms, so the 500 ms target was **not** met. Full figures: [load-test-results.md](load-test-results.md).

The run passes if fewer than 1% of requests fail (`http_req_failed`) and 95% finish within 500 ms (`http_req_duration`). It stops after 14 minutes, before the access tokens expire. It measures one API and one database on your machine, so it does not show how a deployed system would cope with 100,000 users; see [Scalability](#scalability).
