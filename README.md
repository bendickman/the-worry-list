# The Worry List

A full-stack app for working through worries with a structured, CBT-style exercise: record the situation, the emotions and how anxious it made you, the thoughts and beliefs behind it, the thinking style, a balanced response and the actions you'll take. Items can be updated as you reflect and marked complete once dealt with.

The back end is a .NET 10 Web API following clean architecture with CQRS-style handlers; the front end is a React and TypeScript single-page app served by the API.

![.NET 10](https://img.shields.io/badge/.NET-10-512BD4) ![React 18](https://img.shields.io/badge/React-18-61DAFB) ![PostgreSQL](https://img.shields.io/badge/PostgreSQL-336791)

## Architecture

```mermaid
flowchart TD
    UI[React SPA<br/>worry-list-client-app] -->|REST + JWT| API
    subgraph Backend
      API[TheWorryList.API<br/>controllers, auth, security headers] --> APP[TheWorryList.Application<br/>MediatR commands and queries, validation]
      API --> INFRA[TheWorryList.Infrastructure<br/>user accessor, resource authorization]
      INFRA --> APP
      APP --> PERS[TheWorryList.Persistence<br/>EF Core DbContext, migrations, seed]
      APP --> DOM[TheWorryList.Domain<br/>entities, DTOs]
      PERS --> DOM
    end
    PERS --> DB[(PostgreSQL)]
```

Inspired by Jason Taylor's [Clean Architecture](https://github.com/jasontaylordev/CleanArchitecture) template.

| Project | Responsibility |
|---|---|
| `TheWorryList.API` | Thin controllers that send MediatR requests, JWT authentication, a global authorize filter, exception middleware, security headers (CSP, X-Frame-Options, referrer policy) and serving the built React app. |
| `TheWorryList.Application` | One folder per feature (`Account`, `WorryItems`), each use case a command or query with its handler and FluentValidation rules. Handlers return a `Result<T>` so controllers map outcomes to HTTP responses in one place. |
| `TheWorryList.Domain` | `WorryItem` and the Identity `AppUser`. |
| `TheWorryList.Persistence` | EF Core `DataContext`, migrations and seed data. |
| `TheWorryList.Infrastructure` | Current-user access and the `IsUserWorryItem` policy, which stops users reading or changing items they don't own. |
| `worry-list-client-app` | React 18 and TypeScript with MobX state, Formik and Yup forms, Semantic UI and infinite-scroll paging. |

### Design decisions

- **Requests, not services.** Each use case is a small MediatR handler, which keeps controllers thin and makes each operation easy to find and test on its own.
- **Explicit mapping.** Read models are built with a LINQ projection that EF Core translates to SQL, and updates copy only the fields a user can edit, so no request can overwrite ownership or audit fields.
- **Paging in headers.** List endpoints return the page of items in the body and pagination details in a `Pagination` response header, which the client uses for infinite scroll.
- **Secure by default.** Every endpoint requires a JWT unless it opts out, and resource ownership is enforced with an authorization policy rather than ad hoc checks.

## Tech stack

**Back end:** .NET 10, ASP.NET Core Web API, Entity Framework Core 10 with Npgsql (PostgreSQL), ASP.NET Core Identity, JWT bearer authentication, MediatR, FluentValidation, Swashbuckle, NWebsec security headers.

**Front end:** React 18, TypeScript, MobX, React Router, Formik, Yup, Axios, Semantic UI React.

**Delivery:** Dockerfile (multi-stage, `mcr.microsoft.com/dotnet/aspnet:10.0`), GitHub Actions to build and push the image, Fly.io configuration.

## Running locally

Prerequisites: the [.NET 10 SDK](https://dotnet.microsoft.com/download), Node.js 18 or later and Docker.

1. Start PostgreSQL. The credentials match `appsettings.Development.json`:

   ```bash
   docker run --name worrylist-db -e POSTGRES_USER=admin -e POSTGRES_PASSWORD=secret -e POSTGRES_DB=theworrylist -p 5432:5432 -d postgres:17
   ```

2. Run the API. It applies migrations and seeds demo users on start-up:

   ```bash
   dotnet run --project TheWorryList.API
   ```

   The API listens on http://localhost:5000, with Swagger UI at http://localhost:5000/swagger.

3. Run the React app with hot reload, in a second terminal:

   ```bash
   cd worry-list-client-app
   npm install
   npm start
   ```

   It opens on http://localhost:3000 and calls the API at http://localhost:5000/api.

Demo users `ben@test.com`, `rob@test.com` and `fred@test.com` are seeded; their password is in `TheWorryList.Persistence/Seed.cs`. You can also register a new account.

To serve the production build from the API instead, run `npm run build` in the client folder. It writes the bundle to `TheWorryList.API/wwwroot`.

### Docker

```bash
docker build -t the-worry-list .
docker run -p 8080:8080 -e DATABASE_URL=postgres://admin:secret@host.docker.internal:5432/theworrylist -e TokenKey=<a long random key> the-worry-list
```

Outside Development, the connection string comes from a Fly.io-style `DATABASE_URL`.

## API

All endpoints except login and register need `Authorization: Bearer <token>`.

| Method | Route | Description |
|---|---|---|
| `POST` | `/api/user/login` | Log in, returns a JWT |
| `POST` | `/api/user/register` | Register, returns a JWT |
| `GET` | `/api/user` | The current user |
| `GET` | `/api/my-worry-items` | The current user's items, paged and filterable by completion |
| `GET` | `/api/my-worry-items/{id}` | One item (owner only) |
| `POST` | `/api/my-worry-items` | Create an item |
| `PUT` | `/api/my-worry-items/{id}` | Update an item (owner only) |
| `POST` | `/api/my-worry-items/{id}/complete` | Mark an item complete (owner only) |
| `DELETE` | `/api/my-worry-items/{id}` | Delete an item (owner only) |

## What I'd do next

- Move the client from Create React App to Vite, and to React Router 6.
- Add unit tests for the handlers and API tests with `WebApplicationFactory` and Testcontainers for PostgreSQL.
- Move the JWT key and connection details to a secret store, and add refresh tokens.
