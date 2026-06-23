Create a new micro-frontend app named `$ARGUMENTS` in this Gio.Residents project and wire it into the Gio host shell.

## Project context

This is a micro-frontend monorepo using **Module Federation** (`@originjs/vite-plugin-federation`), React 18, TypeScript, and Vite 5.

| Role | Path | Port |
|------|------|------|
| Host shell | `host/gio/` | 5173 |
| Residents remote | `apps/resident.app/` | 5174 |
| Each new remote | `apps/[name].app/` | 5174 + N |

**Port rule**: count the remotes already declared in `host/gio/vite.config.ts` and assign `PORT = 5174 + count`.

**Naming conventions**
- Folder: `apps/[name].app/` (lowercase arg)
- Federation name: `[name]App` (camelCase, e.g. `warehouseApp`)
- Exposed component: `[Name]Page` (PascalCase, e.g. `WarehousePage`)
- Remote entry import key: `[name]App/[Name]Page`

---

## Step 1 — Determine the port

Read `host/gio/vite.config.ts`. Count the number of keys inside the `remotes: { ... }` object. Set `PORT = 5174 + count`.

---

## Step 2 — Create `apps/[name].app/`

Create every file listed below. Use `apps/resident.app/` as the reference implementation — copy structure and style exactly.

### `package.json`
```json
{
  "name": "[name].app",
  "private": true,
  "version": "0.0.1",
  "type": "module",
  "scripts": {
    "dev": "vite",
    "build": "tsc -b && vite build",
    "preview": "vite preview --port PORT"
  },
  "dependencies": { "react": "^18.3.1", "react-dom": "^18.3.1" },
  "devDependencies": {
    "@originjs/vite-plugin-federation": "^1.3.6",
    "@types/react": "^18.3.5",
    "@types/react-dom": "^18.3.0",
    "@vitejs/plugin-react": "^4.3.1",
    "typescript": "^5.5.3",
    "vite": "^5.4.1"
  }
}
```

### `tsconfig.json`, `tsconfig.app.json`, `tsconfig.node.json`
Identical to `apps/resident.app/` — copy them verbatim.

### `vite.config.ts`
```ts
import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'
import federation from '@originjs/vite-plugin-federation'

export default defineConfig({
  plugins: [
    react(),
    federation({
      name: '[name]App',
      filename: 'remoteEntry.js',
      exposes: { './[Name]Page': './src/[Name]Page.tsx' },
      shared: ['react', 'react-dom'],
    }),
  ],
  build: { target: 'esnext', modulePreload: { polyfill: false } },
  server: { port: PORT },
  preview: { port: PORT },
})
```

### `index.html`
Standard Vite HTML template, title set to `[Name]`.

### `src/main.tsx`
```ts
import('./bootstrap')
```

### `src/bootstrap.tsx`
Standard React 18 `createRoot` render of `<App />`, importing `./App.tsx` and `./index.css`.

### `src/App.tsx`
```tsx
import [Name]Page from './[Name]Page'
import './App.css'

export default function App() {
  return <[Name]Page />
}
```

### `src/[Name]Page.tsx`
A placeholder page component styled like `ResidentsPage` — page wrapper div, header with title and subtitle, a primary action button, and an empty-state message instead of a table. Import `./[Name]Page.css`.

### `src/[Name]Page.css`
Same CSS structure as `ResidentsPage.css` — `.[ name]-page`, `.[name]-header`, `.[name]-title`, `.[name]-subtitle`, `.btn-primary`, `.empty-state`.

### `src/App.css`, `src/index.css`, `src/vite-env.d.ts`
Copy verbatim from `apps/resident.app/src/`.

---

## Step 3 — Update `host/gio/vite.config.ts`

Add a new entry to the `remotes` object:
```ts
[name]App: 'http://localhost:PORT/assets/remoteEntry.js',
```

---

## Step 4 — Update `host/gio/src/remotes.d.ts`

Append:
```ts
declare module '[name]App/[Name]Page' {
  import type { ComponentType } from 'react'
  const [Name]Page: ComponentType
  export default [Name]Page
}
```

---

## Step 5 — Update `host/gio/src/App.tsx`

1. Add a lazy import at the top with the existing ones:
   ```ts
   const [Name]Page = lazy(() => import('[name]App/[Name]Page'))
   ```

2. Add `'[name]'` to the `Page` union type.

3. Add a nav button in the sidebar `<nav>` alongside the existing ones:
   ```tsx
   <button
     className={`nav-item ${activePage === '[name]' ? 'nav-item--active' : ''}`}
     onClick={() => setActivePage('[name]')}
   >
     <span className="nav-item-icon">ICON</span>
     [Name]
   </button>
   ```
   Pick a relevant emoji for ICON.

4. Add the page render in `<main>` alongside the existing ones:
   ```tsx
   {activePage === '[name]' && (
     <Suspense fallback={<div className="loading">Loading…</div>}>
       <[Name]Page />
     </Suspense>
   )}
   ```

---

## Step 6 — Install dependencies

Run `npm install` inside `apps/[name].app/`.

---

## Done

Confirm the app was created and list the files that were modified in the host.
