# React + Vite

This template provides a minimal setup to get React working in Vite with HMR and some ESLint rules.

Currently, two official plugins are available:

- [@vitejs/plugin-react](https://github.com/vitejs/vite-plugin-react/blob/main/packages/plugin-react) uses [Babel](https://babeljs.io/) (or [oxc](https://oxc.rs) when used in [rolldown-vite](https://vite.dev/guide/rolldown)) for Fast Refresh
- [@vitejs/plugin-react-swc](https://github.com/vitejs/vite-plugin-react/blob/main/packages/plugin-react-swc) uses [SWC](https://swc.rs/) for Fast Refresh

## React Compiler

The React Compiler is not enabled on this template because of its impact on dev & build performances. To add it, see [this documentation](https://react.dev/learn/react-compiler/installation).

## Expanding the ESLint configuration

If you are developing a production application, we recommend using TypeScript with type-aware lint rules enabled. Check out the [TS template](https://github.com/vitejs/vite/tree/main/packages/create-vite/template-react-ts) for information on how to integrate TypeScript and [`typescript-eslint`](https://typescript-eslint.io) in your project.

---

## Super Admin Mission Control

The storefront now ships with an isolated super-admin workspace that mirrors the enterprise schema (Core, Catalog, Pricing, Inventory, Sales, Shipping, etc.). Access is deliberately hidden behind an environment-configurable path and a rotating access code.

### Configure secrets

Update `.env` with values that are hard to guess:

```env
VITE_SUPER_ADMIN_BASE_PATH=/core-network/pulse    # hidden entry path
VITE_SUPER_ADMIN_ACCESS_CODE=LF-Core-2025         # rotating access code
VITE_SUPER_ADMIN_ALLOWED_USERS=store.admin@demo.lk,ops@demo.lk
```

Each allowed email must match exactly. Only visitors that navigate to `${VITE_SUPER_ADMIN_BASE_PATH}/identity-check` and provide a valid email + access code can reach `${VITE_SUPER_ADMIN_BASE_PATH}/workspace`.

### Feature set

- Mission-control layout with left rail per schema (Core/Security, Customers, Catalog, Pricing, Inventory, Stores, Sales, Shipping, Payments, Returns, Marketing, Operations, Analytics).
- KPI cards, watchlists, and CRUD-ready data tables wired to mock payloads taken directly from the SQL sample data set.
- Sidebar logout + quick actions, responsive layout, and minimalist cards inspired by the reference UI.

Extend each module by swapping the mock payload in `src/features/Admin/data/dashboardData.js` with live API calls (CQRS endpoints in `backendCleanArchitecture`). Guard the workspace further by rotating `VITE_SUPER_ADMIN_ACCESS_CODE` via your secrets manager.
