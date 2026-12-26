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

The API client uses relative `/api` URLs and same-origin HttpOnly cookies. Vite proxies requests to `http://localhost:5057`. Production must expose the API under the frontend's public origin. `VITE_API_BASE_URL` is no longer used.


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

The layout restores authentication through `/api/auth/me` before rendering protected pages. The dashboard uses the returned email and roles. Cookies are sent automatically; unsafe requests include an antiforgery header. Expired sessions redirect to `/login`, while network and server failures offer retry without clearing authentication. Remember me persists login for seven days; normal sessions have an eight-hour ticket lifetime. See the root README for deployment and isolated browser-test instructions.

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
