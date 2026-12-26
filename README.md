# PeopleCore

PeopleCore is a full-stack Human Resources Information System (HRIS) for managing employees, organizational structure, leave, attendance, and payroll workflows.

The repository contains a .NET REST API and a SvelteKit frontend. The application uses cookie authentication and role-based access for Admin, HR, and Employee users.

## Features

- Employee records and employment details
- Departments, positions, and organizational structure
- Leave requests, balances, and approval workflow
- Employee attendance and clock-in/clock-out
- Salary components and basic pay runs
- cookie authentication with role-based authorization
- FluentValidation and a consistent API response format
- SQL Server persistence through Entity Framework Core migrations

## Current application

The frontend currently includes:

- A public landing page at `/`
- Login and registration at `/login` and `/register`
- A role-aware dashboard at `/dashboard`
- Employee, department, leave, payroll, and attendance routes
- API integration with HttpOnly cookie authentication

Some module screens are still early-stage and need further CRUD forms, API response alignment, richer dashboard data, and production polish.

## Technology stack

| Area | Technology |
| --- | --- |
| Backend | .NET 10, ASP.NET Core Web API |
| Architecture | Layered Domain / Application / Infrastructure / API |
| Database | SQL Server with Entity Framework Core |
| Authentication | ASP.NET Identity cookies |
| Validation | FluentValidation |
| API documentation | OpenAPI |
| Frontend | SvelteKit 3, Svelte 5, TypeScript |
| Frontend tooling | Vite, Tailwind CSS, Vitest |

## Repository structure

```text
people-core/
├── backend/
│   ├── PeopleCore.Api/             # Controllers, middleware, startup
│   ├── PeopleCore.Application/     # DTOs, validators, service contracts
│   ├── PeopleCore.Domain/          # Domain entities and business concepts
│   ├── PeopleCore.Infrastructure/  # EF Core, database, security, services
│   └── PeopleCore.sln
├── frontend/                       # SvelteKit web application
├── plan.md                         # Long-form product and implementation roadmap
└── README.md
```

## Prerequisites

Install the following before starting development:

- .NET SDK 10
- Node.js and npm
- SQL Server or SQL Server Express
- Git

## Backend setup

1. Configure the database connection in `backend/PeopleCore.Api/appsettings.json`, or provide the same settings through an environment-specific configuration file. Replace the placeholder connection string with a local SQL Server connection string.

2. Local development uses HTTP cookies. Production requires HTTPS and a persistent Data Protection key directory; see the authentication deployment notes below.

3. Restore and build the solution:

   ```bash
   dotnet restore backend/PeopleCore.sln
   dotnet build backend/PeopleCore.sln
   ```

4. Start the API:

   ```bash
   dotnet run --project backend/PeopleCore.Api/PeopleCore.Api.csproj
   ```

The development API runs at `http://localhost:5057`. On startup, the API applies Entity Framework migrations and seeds roles and development users. Seeded passwords are intentionally not documented here.

When running in Development, the OpenAPI document is available at:

```text
http://localhost:5057/openapi/v1.json
```

## Frontend setup

From the frontend directory:

```bash
cd frontend
npm install
npm run dev
```

The SvelteKit development server is normally available at `http://localhost:5173`.

The API client always calls relative `/api` URLs. Vite proxies these to `http://localhost:5057` in development. Production must route `/api` to the .NET API under the same public origin as the frontend. `VITE_API_BASE_URL` is no longer used.

Useful frontend commands:

```bash
npm run check      # Svelte and TypeScript checks
npm run build      # Production build
npm run preview    # Preview the production build
npm run test       # Run unit tests
npm run lint       # Prettier and ESLint checks
```

More frontend-specific details are in [frontend/README.md](frontend/README.md).

## Authentication and roles

The authentication flow is:

1. Register or log in through the frontend. Login has an unchecked **Remember me for seven days** option.
2. The backend sets an HttpOnly `PeopleCore.Auth` cookie. The response contains email and roles, never an access token.
3. Normal login and registration use an eight-hour authentication ticket with a session cookie. Remember me uses a persistent seven-day cookie. Neither lifetime slides with activity.
4. The frontend restores the user through `GET /api/auth/me`, including on refresh and new tabs. Closing a tab does not clear the cookie; browser session-restoration behavior may also preserve session cookies, but the server still enforces ticket expiry.
5. `GET /api/auth/csrf` returns an antiforgery request token; unsafe requests send it in `X-CSRF-TOKEN`. The helper obtains a new token after login, registration, or logout. Cookies are sent automatically through same-origin requests.
6. `POST /api/auth/logout` clears authentication. Protected API endpoints return 401 for missing/expired authentication and 403 for insufficient permissions. Roles and employee claims remain enforced on the backend.

Inactive users are rejected on login and subsequent requests. Identity checks security stamps periodically (the default interval is 30 minutes), so password resets invalidate existing sessions at the next stamp validation. Seed-password synchronization remains authoritative.

### Authentication deployment and migration

- Deploy the frontend and `/api` together. Existing JWT sessions require one fresh login; no application database migration is needed.
- Serve the public origin over HTTPS. Authentication and antiforgery cookies are Secure outside Development, HttpOnly, SameSite=Lax, and scoped to `/` without a Domain attribute.
- When terminating TLS at a proxy, forward `X-Forwarded-Proto: https`. Configure its trusted address with `ReverseProxy__KnownProxies__0` (and additional indexed entries as needed); loopback proxies are trusted by the framework default. Never trust arbitrary forwarded headers from the internet.
- Set `DataProtection__KeysPath` to a durable directory outside the repository, writable only by the API service identity. Retain these keys across restarts/deployments; all replicas must share the same key ring and application name (`PeopleCore`). Protect the directory with storage encryption and access controls. Losing keys invalidates cookies.
- Local development uses the platform's default Data Protection key persistence unless `DataProtection__KeysPath` is configured. Do not commit key files, database credentials, or real secrets.
- `/api/health/auth` reports whether the Identity application authentication scheme is configured. It no longer checks JWT secrets.

### Authentication tests

```powershell
dotnet test backend/PeopleCore.Api.Tests -c Release
```

Tests replace SQL Server with isolated in-memory SQLite and use ephemeral test keys; they never connect to the configured Azure database. The optional browser test starts its own disposable API and proxies browser requests to it. With the frontend running on port 5173 and a Playwright browser installed:

```powershell
$env:PEOPLECORE_BROWSER_TESTS = '1'
# Optional: use an installed Edge browser instead of Playwright Chromium.
$env:PLAYWRIGHT_CHANNEL = 'msedge'
dotnet test backend/PeopleCore.Api.Tests -c Release --filter FullyQualifiedName~BrowserTests
```

Set `PEOPLECORE_FRONTEND_URL` if using a different local frontend URL. The browser test covers navigation, refresh, new tabs, persistence, logout, expired authentication, and server-error handling.

| Role | Typical access |
| --- | --- |
| Employee | Personal dashboard, attendance, leave requests, and personal leave history |
| HR | Employee records, departments, leave approvals, attendance visibility, and payroll workflows |
| Admin | HR capabilities plus system and role administration as those features are expanded |

## Main routes

| Route | Purpose |
| --- | --- |
| `/` | Public PeopleCore landing page |
| `/login` | User login |
| `/register` | User registration |
| `/dashboard` | Role-aware authenticated dashboard |
| `/employees` | Employee management |
| `/departments` | Department management |
| `/leave` | Leave requests and approval workflow |
| `/attendance` | Clock-in/out and attendance history |
| `/payroll` | Payroll and pay-run screens |

## API areas

The API is organized around these controller areas:

- `/api/auth`
- `/api/employees`
- `/api/departments`
- `/api/positions`
- `/api/leave`
- `/api/attendance`
- `/api/payroll`
- `/api/health`

Use the OpenAPI document while the backend is running to inspect request and response details.

## Development notes

- The database is migrated automatically when the API starts.
- Keep local connection strings and Data Protection keys outside committed source.
- The frontend is a SvelteKit application using Vite for development and builds.
- The default SvelteKit adapter is still used; configure a deployment adapter before deploying to a specific hosting platform.
- `plan.md` contains the broader roadmap, domain model, and staged delivery plan.

## Roadmap

The next frontend improvements include completing CRUD workflows, aligning every screen with the backend response shapes, adding richer dashboard summaries, improving validation and notifications, and adding broader automated tests.
