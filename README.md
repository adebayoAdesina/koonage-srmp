# Koonage Service Request Management Platform

A full-stack service request management platform where **Customers** submit and track service requests and **Administrators** assign, update, and resolve them with a complete status history.

## Tech Stack

- **Frontend (`frontend/`)**: React 19, TypeScript, Vite, Tailwind CSS v4, shadcn/ui primitives, Redux Toolkit, React Router, Axios, Formik + Yup, Framer Motion, Iconify (`lucide`)
- **Backend (`backend/`)**: .NET 10 Web API using Vertical Slice Architecture, Carter (Minimal APIs), Cortex.Mediator (CQRS), FluentValidation, Mapster, Entity Framework Core, ASP.NET Core Identity, JWT Bearer authentication, Serilog, OpenAPI + Scalar, and PostgreSQL
- **Containers**: Docker & Docker Compose

## Project Structure

```text
srmp/
├── .claude/                 # Project architecture rules and guidelines
├── backend/
│   ├── Srmp.slnx            # .NET solution file
│   └── Srmp.Api/            # Vertical Slice .NET 10 Web API, EF Core, Auth, OpenAPI
├── frontend/
│   └── src/
│       ├── app/             # Redux store configuration
│       ├── components/      # Shared layout and shadcn/ui primitives
│       ├── features/        # Auth and service request slices, types, and UI
│       ├── lib/             # Axios API client and utilities
│       └── pages/           # Login, Register, Dashboard, New Request, Request Detail
└── docker-compose.yml
```

## Running the Project

### Frontend (Docker Compose)

```bash
docker compose up --build
```

Open `http://localhost:5173`. After changing frontend dependencies:

```bash
docker compose up --build -V
```

### Frontend (Local)

```bash
cd frontend
npm ci
npm run dev      # starts Vite dev server
npm run build    # runs tsc --noEmit && vite build
```

> **Development mode**: On `/login`, you can use the **Demo customer** or **Demo admin** shortcuts in development to explore the full UI (dashboard metrics, filtering, creating requests, assigning, status updates, and history) without a running API server.

### Backend (.NET 10)

Copy `.env.example` to `.env` and `.env.development.example` to `.env.development` and fill them in; see [backend/README.md](backend/README.md). Then `docker compose up --build` starts PostgreSQL, the API (docs at `http://localhost:8080/scalar/v1`) and the frontend. Migrations and the seed administrator are applied on startup. In Development, password reset links are written to the API log.

Tests need Docker running: `dotnet test backend/Srmp.slnx`.

To run without Docker, set `ASPNETCORE_ENVIRONMENT=Development`, update `DatabaseSettings:ConnectionString` in `backend/Srmp.Api/appsettings.json` (or provide environment variables / `.env`) to point to a PostgreSQL instance, then run:

```bash
cd backend
dotnet build Srmp.slnx
dotnet run --project Srmp.Api
```

When running, OpenAPI documentation is available via Scalar at `/scalar/v1`.
