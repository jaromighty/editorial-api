# Editorial API

A small ASP.NET Core API for collaborative content editing. It is built in thin slices, with
integration tests at every step. The goal is to demonstrate optimistic concurrency, role-based
access, and CI in a compact, reviewable codebase.

## Why I built it

I previously shipped a CMS in PHP that handled permissions, record locking, and content
assignment for a learning platform. This project rebuilds the core of that problem the .NET way
and lets me compare the two approaches.

## Tech stack

- ASP.NET Core (minimal APIs)
- Entity Framework Core with SQLite
- xUnit and `WebApplicationFactory` for integration tests
- Swagger UI for exploring the API

## Run it

Prerequisite: the .NET SDK.

```bash
dotnet ef database update --project src/EditorialApi.Api
dotnet run --project src/EditorialApi.Api
```

Then open `/swagger` on the port shown in the console.

Run the tests:

```bash
dotnet test
```

## API overview

| Method | Route            | Success | Errors   | Notes                      |
| ------ | ---------------- | ------- | -------- | -------------------------- |
| POST   | `/articles`      | 201     | 400      | Title and body are required |
| GET    | `/articles`      | 200     |          | Newest first               |
| GET    | `/articles/{id}` | 200     | 404      |                            |
| PUT    | `/articles/{id}` | 200     | 400, 404 | Replaces title, body, status |
| DELETE | `/articles/{id}` | 204     | 404      |                            |

Validation failures return an RFC 7807 problem-details body. No authentication yet (planned).

## Key design decisions

- **DTO records at the boundary.** Requests and responses are immutable records. Entities never
  leave the API layer, so the database shape can change without breaking clients.
- **Validation returns structured errors.** Each request record validates itself and the endpoint
  returns a problem-details response with per-field messages.
- **Tests use a real SQLite file, not EF's InMemory provider.** Each test class gets a throwaway
  database file. The InMemory provider does not enforce concurrency tokens, which the next slice
  depends on.
- **Migrations in the app, `EnsureCreated` in tests.** The app's schema is versioned through
  migrations; tests build the schema straight from the model for speed.
- **Optimistic concurrency.** Nobody is blocked and conflicts are detected at save time, but someone
  has to resolve the conflict.

## Testing

Integration tests call the real HTTP pipeline through `WebApplicationFactory`. Currently covered:
create then fetch, validation failure (400), update then fetch, update with concurrency locking for two users,
and delete then fetch (404).

## Roadmap

- [x] Slice 1: Article entity, EF Core, create and get endpoints
- [x] Slice 2: full CRUD, validation, integration tests
- [x] Slice 3: optimistic concurrency (HTTP 409 on conflicting edits)
- [ ] Slice 4: JWT auth with Editor and Admin policies
- [ ] Slice 5: GitHub Actions CI

## How I built it with AI

<!-- Fill in with your own words. Suggested points: -->

- Worked in thin slices, one commit per slice, so the history shows the process.
- I wrote the spec for each slice and directed AI to generate the code, then reviewed it before
  committing.
- **A mistake the tests caught:** AI-generated changes for the CRUD slice dropped the
  get-by-id endpoint. The integration tests failed with 405 responses, which made the missing
  route obvious, and I restored it. This is why every slice ships with tests.

## What I'd do next

Audit trail (who changed what and when), pagination, Docker, and a React front end.