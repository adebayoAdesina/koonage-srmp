# Koonage web app

React 19, TypeScript and Vite, with Tailwind CSS, Redux Toolkit, React Router, axios, Formik and Yup.

## Run it without Docker

You need Node.js 22 and the API running; see [backend/README.md](../backend/README.md#run-without-docker).

```bash
cd frontend
npm ci
npm run dev
```

Open <http://localhost:5173>.

Calls to `/api` are forwarded to `http://localhost:8080`. If your API is elsewhere, set `API_PROXY_TARGET`:

```bash
# Git Bash, macOS or Linux
API_PROXY_TARGET=http://localhost:5000 npm run dev
```

```powershell
# PowerShell
$env:API_PROXY_TARGET = 'http://localhost:5000'; npm run dev
```

## Run it with Docker

From the repository root:

```bash
docker compose up --build
```

After changing dependencies, add `-V` to refresh the container's `node_modules`.

## Build

```bash
npm run build    # type-check, then build into dist/
```

## Layout

```text
src/
  app/          routes and Redux store
  components/   layout and shared UI
  features/     auth, dashboard, requests and team
  lib/          axios client and token storage
  pages/        one file per screen
```
