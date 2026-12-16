# PeopleCore frontend

The PeopleCore frontend is a SvelteKit application built with Svelte 5, TypeScript, Vite, and Tailwind CSS. It provides the public PeopleCore landing page and authenticated role-aware experiences for Admin, HR, and Employee users.

## Requirements

- Node.js
- npm
- A running PeopleCore API, normally at `http://localhost:5057`

## Install and run

```bash
npm install
npm run dev
```

The development server is normally available at `http://localhost:5173`.

## API configuration

The API client reads `VITE_API_BASE_URL` and defaults to `http://localhost:5057` when the variable is not set.

For a local `.env` file:

```text
VITE_API_BASE_URL=http://localhost:5057
```

`vite.config.ts` also defines a development `/api` proxy to the backend. If you change the backend port, update the API base URL and proxy target together.

## Routes

- `/` — public landing page
- `/login` — login
- `/register` — registration
- `/dashboard` — authenticated role-aware dashboard
- `/employees` — employee management
- `/departments` — department management
- `/leave` — leave requests and approvals
- `/attendance` — clock-in/out and attendance history
- `/payroll` — payroll screens

The dashboard reads the authenticated user role and shows the navigation and actions intended for that role. The API client attaches the browser session’s JWT bearer token to requests and redirects expired sessions to `/login`.

## Commands

```bash
npm run dev       # Start the development server
npm run check     # Run Svelte and TypeScript checks
npm run build     # Create a production build
npm run preview   # Preview the production build
npm run test      # Run unit tests
npm run lint      # Run Prettier and ESLint checks
npm run format    # Format frontend files
```

## Project layout

```text
src/
├── components/ui/   # Reusable UI components
├── lib/             # API client, types, and shared utilities
└── routes/          # SvelteKit pages and route-specific UI
```

The frontend is still under active development. Some module pages are intentionally minimal while backend response alignment, CRUD workflows, dashboard data, and automated coverage continue to be expanded.
