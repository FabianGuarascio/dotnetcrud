# Movies Backend

A .NET + SQLite backend split into three microservices. See [PLAN.md](PLAN.md) for the full build log and remaining phases.

## Services

| Service            | Responsibility                                      | Swagger URL                          | Owns DB             |
|---------------------|------------------------------------------------------|----------------------------------------|----------------------|
| Movies.Api          | Movie CRUD + Identity/JWT auth (register/login)      | https://localhost:7056/swagger        | `movies.db`          |
| Notifications.Api   | Event log (`MovieCreated`, `MovieRated`, ...)         | https://localhost:7240/swagger        | `notifications.db`   |
| Ratings.Api         | Accepts ratings, computes average, notifies the above | https://localhost:7179/swagger        | `ratings.db`         |

Inter-service calls (Ratings → Movies, Movies/Ratings → Notifications) are plain HTTP, authenticated with a shared `X-Internal-Key` header — not a user JWT. User-facing endpoints are protected by a JWT issued by Movies.Api; Ratings.Api validates the same JWT but never issues one.

## Prerequisites

- .NET 10 SDK
- `dotnet-ef` global tool: `dotnet tool install --global dotnet-ef`
- Trust the local HTTPS dev certificate once per machine:
  ```
  dotnet dev-certs https --trust
  ```
  Without this, server-to-server HTTPS calls between the APIs fail with `SSL connection could not be established` / `UntrustedRoot`.

## First-time setup: secrets

`Jwt:Key` and `InternalApiKey` are not committed to the repo — set them via `dotnet user-secrets` (`appsettings.json` only holds placeholder values). **The values must be identical across all three projects** — Movies.Api issues the JWT, Ratings.Api validates it, and all three check the same internal key.

```
cd src/Movies.Api
dotnet user-secrets set "Jwt:Key" "<a-random-string-at-least-32-characters>"
dotnet user-secrets set "InternalApiKey" "<a-random-string>"

cd ../Notifications.Api
dotnet user-secrets set "InternalApiKey" "<same-value-as-Movies.Api>"

cd ../Ratings.Api
dotnet user-secrets set "Jwt:Key" "<same-value-as-Movies.Api>"
dotnet user-secrets set "InternalApiKey" "<same-value-as-Movies.Api>"
```

`Jwt:Key` must be at least 32 characters (128+ bits) — HMAC-SHA256 signing throws at runtime if it's shorter.

## Running locally

Start in this order — Ratings.Api calls the other two, so they should be up first. Each needs its own terminal, and **must** use the `https` launch profile explicitly (`dotnet run` alone defaults to the first profile in `launchSettings.json`, which is `http`):

```
cd src/Movies.Api
dotnet run --launch-profile https
```
```
cd src/Notifications.Api
dotnet run --launch-profile https
```
```
cd src/Ratings.Api
dotnet run --launch-profile https
```

## Trying it out

1. Open Movies.Api's Swagger (https://localhost:7056/swagger) and `POST /auth/register`, then `POST /auth/login` — copy the returned `token`.
2. Open Ratings.Api's Swagger (https://localhost:7179/swagger), click **Authorize**, enter `Bearer <token>`.
3. Create a movie via `POST /movies` on Movies.Api (also needs the Bearer token).
4. Rate it via `POST /movies/{movieId}/ratings` on Ratings.Api.
5. Confirm the effects:
   - Movies.Api: `GET /movies/{movieId}` — `rating` field reflects the new average.
   - Notifications.Api: `GET /notifications` — a `MovieCreated` and a `MovieRated` entry appear.
   - Ratings.Api: `GET /movies/{movieId}/ratings` — the individual rating is listed.

## Notes

- SQLite is a local-dev choice, not a production one — see PLAN.md's Phase 5 notes on swapping to Azure SQL/Postgres before any real deployment.
- No Docker Compose / message broker — services communicate over plain HTTP, run individually with `dotnet run`.
