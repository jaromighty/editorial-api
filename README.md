# Editorial API

One-line pitch: a small ASP.NET Core API for collaborative content editing,
with optimistic concurrency, role-based access, and tests.

## Why I built it
Short story: I shipped a CMS with locking and permissions in PHP.
This is the same problem solved the .NET way.

## Tech stack
ASP.NET Core, EF Core, SQLite, xUnit, GitHub Actions

## Run it
- Prerequisites
- `dotnet run` and the Swagger URL
- `dotnet test`

## Key design decisions
- **Concurrency:** why optimistic (RowVersion + 409) over pessimistic locking, and the tradeoff
- **DTOs:** records for requests and responses; entities never leave the API layer
- **Auth:** JWT, Editor vs. Admin policies, what each role can do
- **Data:** SQLite for portability; what would change for SQL Server

## API overview
Table of endpoints, roles allowed, and notable status codes (200, 201, 401, 403, 404, 409).

## Testing
What's covered: CRUD, the concurrency conflict, and allowed vs. forbidden roles.

## How I built it with AI
- Worked in thin slices (link to commit history)
- What I directed AI to build vs. what I wrote or reviewed by hand
- One example where I caught and fixed an AI mistake

## What I'd do next
Audit trail, pagination, Docker, a React front end.