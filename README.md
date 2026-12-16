# PeopleCore

PeopleCore is a full-stack Human Resources Information System (HRIS) for managing employees, organizational structure, leave, attendance, and payroll workflows.

The repository contains a .NET REST API and a SvelteKit frontend. The application uses JWT authentication and role-based access for Admin, HR, and Employee users.

## Features

- Employee records and employment details
- Departments, positions, and organizational structure
- Leave requests, balances, and approval workflow
- Employee attendance and clock-in/clock-out
- Salary components and basic pay runs
- JWT authentication with role-based authorization
- FluentValidation and a consistent API response format
- SQL Server persistence through Entity Framework Core migrations

## Current application

The frontend currently includes:

- A public landing page at `/`
- Login and registration at `/login` and `/register`
- A role-aware dashboard at `/dashboard`
- Employee, department, leave, payroll, and attendance routes
- API integration with bearer-token authentication

Some module screens are still early-stage and need further CRUD forms, API response alignment, richer dashboard data, and production polish.

## Technology stack

| Area | Technology |
| --- | --- |
| Backend | .NET 10, ASP.NET Core Web API |
| Architecture | Layered Domain / Application / Infrastructure / API |
| Database | SQL Server with Entity Framework Core |
| Authentication | ASP.NET Identity and JWT bearer tokens |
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

2. Replace the development JWT placeholder with a secure secret of at least 32 bytes. Do not commit real secrets to the repository.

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

The API client reads `VITE_API_BASE_URL`. If it is not set, it uses `http://localhost:5057`:

```text
VITE_API_BASE_URL=http://localhost:5057
```

The Vite configuration also provides an `/api` proxy to the backend for development. Keep the API base URL and backend port aligned when changing the local setup.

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

1. Register or log in through the frontend.
2. The API returns a JWT containing the authenticated user claims and roles.
3. The frontend stores the session token for the browser session.
4. API requests include the token as a bearer token.
5. Backend authorization policies restrict protected operations by role.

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
- Keep local connection strings and JWT secrets outside committed source whenever possible.
- The frontend is a SvelteKit application using Vite for development and builds.
- The default SvelteKit adapter is still used; configure a deployment adapter before deploying to a specific hosting platform.
- `plan.md` contains the broader roadmap, domain model, and staged delivery plan.

## Roadmap

The next frontend improvements include completing CRUD workflows, aligning every screen with the backend response shapes, adding richer dashboard summaries, improving validation and notifications, and adding broader automated tests.
