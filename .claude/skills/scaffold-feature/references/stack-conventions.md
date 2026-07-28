# Stack Conventions

Reference for the `scaffold-feature` skill. Update the marked placeholders once
the real project directories exist.

## Frontend

| Concern     | Choice                                                        |
|-------------|---------------------------------------------------------------|
| Language    | TypeScript, Node 22+                                           |
| Framework   | React 19+                                                      |
| Build       | Vite                                                           |
| Routing     | react-router-dom                                               |
| State       | Redux Toolkit + react-redux                                    |
| Styling     | Tailwind CSS                                                   |
| API client  | Axios, typed client auto-generated from the backend OpenAPI spec |

### Conventions
- **Types come from the generated client.** Import request/response types from
  the generated module; do not redeclare them by hand.
- **State**: one Redux Toolkit slice per resource/domain. Use `createAsyncThunk`
  (or RTK Query if the repo standardizes on it) for API calls. Keep components
  free of raw Axios calls — go through thunks/slices.
- **Components**: function components + hooks. Access state with typed
  `useAppSelector` / `useAppDispatch` wrappers if the repo defines them.
- **Styling**: Tailwind utility classes in JSX. Follow existing spacing/color
  token usage; avoid one-off CSS files unless the repo already has them.
- **Routing**: register routes centrally in the `react-router-dom` config;
  lazy-load pages if that's the existing pattern.

### Commands (verify against `package.json`)
- Install: `npm install`
- Dev server: `npm run dev`
- Build + typecheck: `npm run build`
- Lint: `npm run lint`
- Regenerate API client: see `scripts/regen-api-client.sh` — <!-- PLACEHOLDER: set the real script name -->

## Backend (API)

| Concern         | Choice                              |
|-----------------|-------------------------------------|
| Language/runtime| C# on .NET 9+, ASP.NET Core         |
| API style       | REST, documented with OpenAPI       |

### Conventions
- **REST**: resource-oriented routes, correct HTTP verbs and status codes.
- **DTOs**: explicit request/response types (records). Don't expose domain
  entities directly if the repo uses a DTO boundary.
- **OpenAPI accuracy**: annotate endpoints (`ProducesResponseType`, response
  types, tags/summaries) so the generated spec — and therefore the frontend
  client — is correct.
- **DI**: register services/repositories in the composition root as the repo does.
- **Validation & errors**: follow the existing validation approach and error
  response shape.

### Commands (verify against the repo)
- Build: `dotnet build`
- Run: `dotnet run --project <API csproj>`
- Test: `dotnet test`
- OpenAPI spec: <!-- PLACEHOLDER: how the spec is exported — e.g. GET /swagger/v1/swagger.json while running, or a `dotnet swagger tofile` command -->

## Contract flow (why order matters)

```
backend model/endpoint  ->  OpenAPI spec  ->  generated TS client  ->  Redux + UI
```

The backend is the single source of truth. Every frontend type traces back to a
regenerated client, so the regeneration step is mandatory, never manual.

## Placeholders to resolve

- [ ] `BACKEND_ROOT` — path to the ASP.NET Core API project
- [ ] `FRONTEND_ROOT` — path to the Vite/React app
- [ ] Exact OpenAPI export command
- [ ] Exact client-generation command and generator (e.g. openapi-typescript,
      NSwag, openapi-generator) and where it reads the spec from
