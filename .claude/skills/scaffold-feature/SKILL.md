---
name: scaffold-feature
description: Scaffold a full-stack feature end-to-end across the .NET 9 REST backend and the React 19 + Redux Toolkit + Tailwind frontend, keeping the typed API client in sync from the OpenAPI spec. Use when the user asks to add a feature, add an endpoint, or wire a backend resource through to the UI.
---

# Scaffold Feature

Drive a new feature through every layer of the stack in the correct order, so the
backend contract is the source of truth and the frontend consumes a freshly
generated, typed client.

## Stack (source of truth)

See `references/stack-conventions.md` for the full conventions. In short:

- **Backend**: C# / .NET 9+, ASP.NET Core, REST documented with OpenAPI.
- **Frontend**: TypeScript (Node 22+), React 19+, Vite, react-router-dom,
  Redux Toolkit + react-redux, Tailwind CSS, Axios via a client auto-generated
  from the backend OpenAPI spec.

## Before you start

1. **Locate the projects.** Find the backend and frontend roots. Do not assume;
   confirm with the user or search:
   - Backend: the directory containing a `*.csproj` for the API (an
     ASP.NET Core project with a `Program.cs` and controllers/endpoints).
   - Frontend: the directory containing `package.json` with `react` and `vite`.
   Record these as `BACKEND_ROOT` and `FRONTEND_ROOT` for the rest of the run.
2. **Read one existing example of each artifact** you are about to create
   (an existing endpoint/controller, DTO, Redux slice, page/component). Match its
   structure, naming, and error-handling exactly. Never invent a pattern the repo
   does not already use.
3. **Confirm the feature contract** with the user if unclear: resource name,
   HTTP methods, request/response shape, auth requirements.

## Workflow — do the steps in this order

### Step 1: Backend — model + endpoint
Work in `BACKEND_ROOT`.
1. Add/extend the domain model and DTOs (request + response records).
2. Add the endpoint (controller action or minimal-API route) following the
   existing REST conventions: route naming, status codes, validation,
   `ProducesResponseType` / OpenAPI annotations so the spec is accurate.
3. Wire up any service/repository dependencies via DI as the repo does.
4. Build the backend to confirm it compiles: `dotnet build`.

### Step 2: Regenerate the OpenAPI spec
The typed client must be generated from the *current* spec, not hand-edited.
1. Produce/refresh the OpenAPI document (run the API and hit the OpenAPI
   endpoint, or use the repo's spec-export command — check `references/stack-conventions.md`
   and existing scripts).
2. Save it to the location the client generator reads from.

### Step 3: Regenerate the typed API client
Work in `FRONTEND_ROOT`.
1. Run the client generation command (see `scripts/regen-api-client.sh` and the
   repo's `package.json` scripts).
2. Confirm the new operation/types appear in the generated client output.
   Do NOT manually edit generated files.

### Step 4: Frontend — state + UI
Work in `FRONTEND_ROOT`.
1. **Redux Toolkit**: add a slice (or extend one) and async thunk(s) that call
   the generated client. Type everything from the generated models.
2. **Routing**: register any new route in the `react-router-dom` config.
3. **Component/page**: build the React 19 component, style with Tailwind
   utility classes (match the existing design conventions), read/dispatch via
   `react-redux` hooks. No inline styles or ad-hoc CSS unless the repo does that.
4. Handle loading / error / empty states consistently with sibling components.

### Step 5: Verify end-to-end
1. Typecheck + build the frontend: `npm run build` (or the repo's equivalent).
2. Run linters/tests that exist for the touched areas.
3. If a dev environment is available, exercise the flow: call the new endpoint
   through the UI and confirm data round-trips.
4. Report what changed per layer and any commands the user should run.

## Guardrails
- Backend contract first, client generation second, UI last — never skip regen.
- Never hand-edit generated client code; change the backend and regenerate.
- Mirror existing repo patterns over anything suggested here.
- If a required directory, command, or convention can't be found, ask the user
  rather than guessing.
