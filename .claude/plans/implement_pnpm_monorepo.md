# Plan — Convert the frontend to a pnpm workspace with a shared dependency catalog

## Goal

Replace the four independent npm packages (one host + three Module-Federation remotes) with a **single pnpm workspace** rooted at the repo. Common dependencies are declared **once** in a pnpm **catalog** (`pnpm-workspace.yaml`) and referenced from every package via the `catalog:` protocol, so versions live in one place, one lockfile governs the whole tree, and `react`/`react-dom` resolve to a single version (which is exactly what Module Federation's `shared` array needs).

The .NET solution under `apis/` and the SQL project under `db/` are **out of scope** — they are not npm packages and the workspace globs must not include them.

> This document is a migration specification, not the code. Execute it in the order given in §7 Migration sequence.
>
> **Status — implemented & verified (2026-06-24).** The migration was carried out and all four packages build and run from the workspace. Two things differ from the first draft and are reflected below:
>
> 1. **pnpm version:** the installed toolchain was **9.14.2** (≥ 9.5, so catalogs work), so `packageManager` is pinned to `pnpm@9.14.2` rather than a hypothetical `9.15.0`.
> 2. **Module Federation run topology (important):** a plain `vite` dev server does **not** emit a remote's `remoteEntry.js`, so the host 404s when loading a remote. Remotes must be **built and served via `vite preview`**, while the host runs in `vite` dev. This is encoded in the root `dev` script plus a per-package `start` script (see §5 and §5a). The earlier note claiming `pnpm -r --parallel run dev` would serve federation was wrong and has been corrected.

---

## 1. Current state (verified)

| Package (`name`)  | Path                    | Port | Role                      |
| ----------------- | ----------------------- | ---- | ------------------------- |
| `gio`             | `host/gio/`             | 5173 | Federation **host** shell |
| `resident.app`    | `apps/resident.app/`    | 5174 | remote                    |
| `translation.app` | `apps/translation.app/` | 5176 | remote                    |
| `events.app`      | `apps/events.app/`      | 5177 | remote                    |

- Package manager today: **npm** — each package has its own `package-lock.json` and `node_modules/`. There is **no root `package.json`**.
- **All four `package.json` files declare identical dependencies and version ranges:**

  | Dependency                         | Range     | Kind          |
  | ---------------------------------- | --------- | ------------- |
  | `react`                            | `^18.3.1` | dependency    |
  | `react-dom`                        | `^18.3.1` | dependency    |
  | `@originjs/vite-plugin-federation` | `^1.3.6`  | devDependency |
  | `@types/react`                     | `^18.3.5` | devDependency |
  | `@types/react-dom`                 | `^18.3.0` | devDependency |
  | `@vitejs/plugin-react`             | `^4.3.1`  | devDependency |
  | `typescript`                       | `^5.5.3`  | devDependency |
  | `vite`                             | `^5.4.1`  | devDependency |

- `.gitignore` already ignores `node_modules/`, `dist/`, `.vite/`, `pnpm-debug.log*`. It does **not** ignore `pnpm-lock.yaml` (correct — the lockfile must be committed).
- `.claude/commands/create-app.md` scaffolds new remotes with the hardcoded dependency block above and finishes with `npm install`. It must be updated to the catalog model (see §8).

---

## 2. Decisions baked into this plan

| #   | Decision                                                                                                                                                                                      | Rationale                                                                                                                                                                                                                                                                                                 |
| --- | --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| D1  | **Catalog is the concentration mechanism.** All eight shared packages go into the default `catalog:` in `pnpm-workspace.yaml`; every `package.json` references them as `"<pkg>": "catalog:"`. | A single source of truth for versions. Bump once, every app moves together. Idiomatic pnpm (catalogs, pnpm ≥ 9.5). Keeps each package's dependency list explicit, which Module Federation's `shared` and `tsc -b` both rely on.                                                                           |
| D2  | **Keep deps declared per-package via `catalog:` — do NOT root-hoist the build tools.**                                                                                                        | The rejected alternative (move `vite`/`typescript`/plugins to root `devDependencies` only) creates phantom dependencies and makes each app's build tooling implicit. pnpm's content-addressable store already de-duplicates installs on disk, so listing them per package costs nothing and stays robust. |
| D3  | **Workspace globs are `host/*` and `apps/*` only.**                                                                                                                                           | Excludes `apis/` (.NET) and `db/` (SQL). pnpm only treats a directory as a package if it contains `package.json`, so stray files like `.DS_Store` are ignored.                                                                                                                                            |
| D4  | **One root `package.json` (private, unversioned)** holds workspace orchestration scripts and pins the package manager via `packageManager` (corepack). It declares **no app dependencies**.   | Gives `pnpm -r` / `--filter` entry points without polluting the dependency graph.                                                                                                                                                                                                                         |
| D5  | **Pin pnpm ≥ 9.5 through `packageManager` + corepack.** Catalogs require ≥ 9.5.0.                                                                                                             | Reproducible tooling across machines; `corepack enable` makes the pinned pnpm authoritative.                                                                                                                                                                                                              |
| D6  | **Delete all four `package-lock.json` files and per-package `node_modules/`; commit a single root `pnpm-lock.yaml`.**                                                                         | One lockfile is the point of a workspace. Mixed npm/pnpm lockfiles cause drift.                                                                                                                                                                                                                           |
| D7  | **Catalog keeps the existing caret (`^`) ranges.** Exact pinning is offered as an optional hardening step, not the default.                                                                   | Minimizes behavior change during migration; one lockfile already guarantees a single resolved version per package.                                                                                                                                                                                        |
| D8  | **Module Federation run topology: the host runs `vite` (dev/HMR); the remotes are built and served via `vite preview`.** Encoded in the root `dev` script + a per-package `start` script. | A `vite` dev server does **not** emit a remote's `remoteEntry.js`, so the host gets `404 (Not Found)` when loading a remote. Serving remotes from their built output is the plugin's supported model — the remotes already shipped `preview --port` scripts for exactly this reason. |

---

## 3. Target layout

```
Gio.Residents/
├── package.json                 # NEW — root, private, scripts + packageManager
├── pnpm-workspace.yaml          # NEW — packages globs + catalog
├── pnpm-lock.yaml               # NEW — single lockfile (generated, committed)
├── .npmrc                       # OPTIONAL — only if a plugin needs hoisting (§6)
├── host/
│   └── gio/                     # package.json deps → catalog:  (lockfile + node_modules removed)
└── apps/
    ├── resident.app/            # package.json deps → catalog:
    ├── translation.app/         # package.json deps → catalog:
    └── events.app/              # package.json deps → catalog:
# apis/ and db/ untouched — not part of the workspace
```

---

## 4. `pnpm-workspace.yaml` (NEW, repo root)

```yaml
packages:
  - "host/*"
  - "apps/*"

# Single source of truth for shared versions. Reference with "catalog:" in each package.json.
catalog:
  react: ^18.3.1
  react-dom: ^18.3.1
  "@types/react": ^18.3.5
  "@types/react-dom": ^18.3.0
  "@originjs/vite-plugin-federation": ^1.3.6
  "@vitejs/plugin-react": ^4.3.1
  typescript: ^5.5.3
  vite: ^5.4.1
```

---

## 5. Root `package.json` (NEW, repo root)

```json
{
  "name": "gio-residents-monorepo",
  "private": true,
  "packageManager": "pnpm@9.14.2",
  "engines": {
    "pnpm": ">=9.5.0"
  },
  "scripts": {
    "dev": "pnpm run build:remotes && pnpm -r --parallel run start",
    "build": "pnpm -r run build",
    "build:remotes": "pnpm --filter \"./apps/*\" run build",
    "preview": "pnpm -r --parallel run preview",
    "dev:host": "pnpm --filter gio dev"
  }
}
```

Notes:

- Filter names are the package `name` fields (`gio`, `resident.app`, …), not folder names.
- `dev` is the **single command to run the whole app**: it builds the three remotes, then starts every package's `start` script in parallel — host in `vite` dev, remotes in `vite preview` (see §5a for why).
- `build:remotes` uses the path filter `"./apps/*"` so only the remotes are (re)built; the host needs no build to run in dev.
- `packageManager` is pinned to the installed **`pnpm@9.14.2`**. Run `corepack enable` once so the pinned version is authoritative. Bump this pin together with the toolchain.

### 5a. Run topology — Module Federation

`@originjs/vite-plugin-federation` only emits a remote's `remoteEntry.js` in its **built output**. A plain `vite` dev server does not serve `/assets/remoteEntry.js`, so a host running against a remote in dev mode fails with `GET .../assets/remoteEntry.js 404 (Not Found)` and `Failed to fetch dynamically imported module`. The supported model:

| Role | How it runs | Script |
| --- | --- | --- |
| Host (`gio`) | `vite` dev (keeps HMR) | `start": "vite"` |
| Each remote | `vite build` → `vite preview` (serves the real `remoteEntry.js`) | `start": "vite preview --port <port>"` |

The root `dev` script wires both phases together. **Caveat:** because remotes are served from their build, editing a remote's source does **not** hot-reload — re-run `pnpm dev` (or rebuild that remote and restart its preview). The host hot-reloads normally. For live remote reloads, switch the remote `start` to `vite build --watch` alongside `vite preview` (optional, not done here).

---

## 6. Per-package `package.json` rewrite

Each of the four `package.json` files swaps every version specifier to `catalog:` and gains a **`start` script** for the federation run topology (§5a). `name`, `private`, `version`, `type` are unchanged. Example for `apps/resident.app/package.json`:

```jsonc
{
  "name": "resident.app",
  "private": true,
  "version": "0.0.1",
  "type": "module",
  "scripts": {
    "dev": "vite",
    "build": "tsc -b && vite build",
    "preview": "vite preview --port 5174",
    "start": "vite preview --port 5174", // remote: served from built output
  },
  "dependencies": {
    "react": "catalog:",
    "react-dom": "catalog:",
  },
  "devDependencies": {
    "@originjs/vite-plugin-federation": "catalog:",
    "@types/react": "catalog:",
    "@types/react-dom": "catalog:",
    "@vitejs/plugin-react": "catalog:",
    "typescript": "catalog:",
    "vite": "catalog:",
  },
}
```

Apply the identical `catalog:` substitution to `host/gio`, `apps/translation.app`, and `apps/events.app` (preserving each one's own `preview --port` value). The `start` script differs by role:

- **Remotes** (`resident.app`, `translation.app`, `events.app`): `"start": "vite preview --port <its port>"` — serves the built `remoteEntry.js`.
- **Host** (`gio`): `"start": "vite"` — runs in dev so the shell keeps HMR.

### `.npmrc` (OPTIONAL — add only if needed)

pnpm's strict, symlinked `node_modules` is the desired default and Module Federation works with it. Add an `.npmrc` only if a plugin fails to resolve a transitive dependency during verification:

```ini
# Add ONLY if §9 verification surfaces a plugin resolution error.
# shamefully-hoist=true
```

Prefer leaving this out; reach for it as a last resort.

---

## 7. Migration sequence

Run from the repo root.

1. **Prerequisite:** `corepack enable` (makes the pinned pnpm authoritative). Confirm `pnpm -v` ≥ 9.5.
2. **Add** `pnpm-workspace.yaml` (§4) and root `package.json` (§5).
3. **Rewrite** the four package `package.json` dependency/devDependency specifiers to `catalog:` (§6).
4. **Remove the npm artifacts:**
   ```bash
   rm -f host/gio/package-lock.json apps/*/package-lock.json
   rm -rf host/gio/node_modules apps/*/node_modules
   ```
5. **Install:** `pnpm install` — generates a single root `pnpm-lock.yaml` and a symlinked `node_modules` tree.
6. **Update** `.claude/commands/create-app.md` to the catalog model (§8).
7. **Verify** against §9.
8. **Commit:** the new root files, the four rewritten `package.json`s, `pnpm-lock.yaml`, and the deletion of the four `package-lock.json` files.

---

## 8. Update the `create-app` command

`.claude/commands/create-app.md` currently bakes literal versions into the generated `package.json` and runs `npm install`. Change it so new remotes stay on the catalog:

- **Generated `package.json` dependency block** becomes:
  ```json
  "dependencies": {
    "react": "catalog:",
    "react-dom": "catalog:"
  },
  "devDependencies": {
    "@originjs/vite-plugin-federation": "catalog:",
    "@types/react": "catalog:",
    "@types/react-dom": "catalog:",
    "@vitejs/plugin-react": "catalog:",
    "typescript": "catalog:",
    "vite": "catalog:"
  }
  ```
- **Generated `scripts` block** gains a `start` script so the new remote is served by the root `pnpm dev` (§5a): `"start": "vite preview --port PORT"`. Without it, `pnpm -r --parallel run start` silently skips the package and the host 404s on its `remoteEntry.js`.
- **Step 6 ("Install dependencies")** changes from `npm install` inside the new app to **`pnpm install`** run at the **repo root** (the new folder is picked up automatically by the `apps/*` glob — no workspace edit needed).
- Add a one-line note: any _new_ dependency a remote needs should be added to the `catalog:` in `pnpm-workspace.yaml` first, then referenced as `catalog:`.

---

## 9. Verification checklist (Definition of done)

- [ ] `pnpm install` completes; exactly one `pnpm-lock.yaml` exists at the repo root and no `package-lock.json` remains.
- [ ] No per-package `node_modules/` with duplicate installs — `pnpm list -r react` shows the **same single resolved version** for all four packages (critical for federation `shared`).
- [ ] `pnpm --filter resident.app build` and the other three builds succeed (`tsc -b && vite build`).
- [ ] `pnpm dev` (root) builds the remotes then starts host (5173, dev) + remotes (5174/5176/5177, preview). Each remote's `http://localhost:<port>/assets/remoteEntry.js` returns `200` with `Content-Type: text/javascript` (not an HTML fallback), and opening the host renders each remote page with no 404 / duplicate-React errors. **Verified ✓** (2026-06-24).
- [ ] Changing a version in `pnpm-workspace.yaml` `catalog:` and re-running `pnpm install` updates every package at once (spot-check the lockfile).
- [ ] `apis/` and `db/` are unchanged and not referenced by the workspace.

---

## 10. Risks & notes

- **Module Federation run mode (see §5a):** remotes must be served from their built output (`vite preview`), not a `vite` dev server — otherwise the host 404s on `remoteEntry.js`. Trade-off: no HMR on remote source edits; re-run `pnpm dev` to pick up remote changes. This is a property of the plugin, **not** of the pnpm migration.
- **Module Federation singletons:** the catalog guarantees one `react`/`react-dom` version across host and remotes, so `shared: ['react','react-dom']` deduplicates correctly. This is an improvement over the previous independent-lockfile setup where drift was possible.
- **pnpm strict resolution:** if `@originjs/vite-plugin-federation` or `@vitejs/plugin-react` reports an unresolved transitive import at dev/build time, add the optional `.npmrc` `shamefully-hoist=true` (§6) — do not add it preemptively.
- **CI / other tooling:** any pipeline or script that runs `npm ci` / `npm install` in these folders must switch to `pnpm install` at the root. (None found in-repo today, but check CI config before merging.)
- **Editor workspace:** `Gio.Residents.code-workspace` keeps its folder list; no change required. Optionally add the repo root as a folder so the root scripts are visible.
- **Scope discipline:** keep `apis/` and `db/` out of `pnpm-workspace.yaml`. They have their own build chains (.NET / SQL project) and must not gain a `package.json`.
