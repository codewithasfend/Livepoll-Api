# LivePoll starter (for the Docker for .NET Developers course)

A small voting API with a one-page web UI. No login, no Redis.
This is the app you will Dockerize in the course.

## Run it without Docker for the app (first check)

1. Start PostgreSQL in a container (you only need this one command):

       docker run -d --name livepoll-db -e POSTGRES_PASSWORD=postgres -e POSTGRES_DB=livepoll -p 5432:5432 postgres:17

2. Run the API:

       cd LivePoll.Api
       dotnet run

3. Open http://localhost:5080 (vote page) or http://localhost:5080/scalar (API docs, Development only).
   Health check: http://localhost:5080/health

## Endpoints

| Method | Route                  | What it does                          |
|--------|------------------------|---------------------------------------|
| GET    | /api/polls             | list polls with vote counts           |
| GET    | /api/polls/{id}        | one poll with results                 |
| POST   | /api/polls             | create a poll { question, options[] } |
| POST   | /api/polls/{id}/vote   | vote { optionId }                     |
| GET    | /health                | simple health check                   |

## Notes for the course

- Connection string is `ConnectionStrings:Default` in appsettings.json.
  In Docker you override it with the environment variable `ConnectionStrings__Default`.
- Program.cs uses `EnsureCreated()` and seeds one poll (the API can store many polls; the vote page shows the newest one). Lesson 4.5 replaces this with EF Core migrations.
- If PostgreSQL is not running, the app stops at startup. That is on purpose: it is the reason for healthchecks and depends_on in Module 6.
- Scalar is only enabled in Development, so it is off inside a container unless you set ASPNETCORE_ENVIRONMENT=Development.
- Package versions use wildcards (10.0.*, 2.*). Run `dotnet restore` once and check it builds before recording.
