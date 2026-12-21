# GymFlow API (3-Tier, Code First, Session Auth)

Built to match the coding style/format used in the course repo (`hamid-aiub/.Net_B_Fall_26-27`,
specifically the `Tier_B` and `IntroToWebApi_B` folders): classic `namespace X { }` blocks,
`.BLL` / `.DAL` project naming, lowercase/snake_case entity fields, `Guid` primary keys, Data
Annotations on models, a per-layer `DependencyInjection.cs` extension method, AutoMapper via a
single `MappingProfile : Profile` class, and session-based login with a custom `ActionFilterAttribute`
Guard (`SessionAuthorizer` / `RoleAuthorizer`) instead of `[Authorize]` + JWT.

## Folder layout (matches the repo's `Tier_B` exactly)
`GymFlow.BLL` and `GymFlow.DAL` are **nested inside the `GymFlow` folder**, not placed as sibling
folders next to it — the same way the repo's `Tier_B.BLL` and `Tier_B.DAL` sit inside `Tier_B`.
The solution file (`GymFlow.sln`) also lives inside `GymFlow`, alongside `GymFlow.csproj`.

```
GymFlow/                    <- also the API project's own folder, and where GymFlow.sln lives
├── Controllers/
├── Guard/
├── GymFlow.BLL/            <- nested, not a sibling
│   ├── DTOs/, Mapper/, Helpers/, Services/
├── GymFlow.DAL/            <- nested, not a sibling
│   ├── EF/, Model/, Repositories/
├── Program.cs
├── GymFlow.csproj
├── GymFlow.sln
└── appsettings.json
```

## Projects (3-Tier)
- **GymFlow** — Controllers, `Program.cs`, session setup, Guard attributes (Presentation layer)
- **GymFlow.BLL** — Services, DTOs, AutoMapper profile, helpers (Business layer)
- **GymFlow.DAL** — Models, `AppDbContext`, Repositories (Data layer)

## Models (2 per member, Code First)
| Member | Models |
|---|---|
| A | User, Membership |
| B | WorkoutClass, ClassBooking |
| C | ProgressLog, Payment |

Entities are plain C# classes with Data Annotations (`[Key]`, `[Required]`, `[Table]`, etc.) in
`GymFlow.DAL/Model`. No database exists until you run the EF Core migration — that's the
"Code First" part: code is written first, the database is generated from it.

## How login/roles work here (matches the repo, not JWT)
- `POST /api/auth/login` checks the email/password against the `users` table and, on success,
  stores `userId` and `role` in the ASP.NET Core **Session** (cookie-based).
- `[SessionAuthorizer]` on a controller/action just checks that someone is logged in.
- `[RoleAuthorizer("Admin")]`, `[RoleAuthorizer("Trainer","Admin")]`, etc. check login **and**
  that the session's role is in the allowed list, returning 401/403 otherwise — written the
  same way as the repo's own `SessionAuthorizer : ActionFilterAttribute`.
- Because this is session/cookie-based, test it through Swagger or Postman with "Send cookies"
  enabled (or a tool that keeps cookies between requests) — a bare `curl` per request without a
  cookie jar will not stay logged in.

## Setup
1. Open `GymFlow/GymFlow.sln` in Visual Studio / Rider (the solution file lives inside the
   `GymFlow` folder itself — `GymFlow.BLL` and `GymFlow.DAL` are nested subfolders of `GymFlow`,
   matching the course repo's own `Tier_B` layout).
2. Update the connection string in `GymFlow/appsettings.json` if your SQL Server instance isn't
   the default LocalDB.
3. Restore and create the database:
   ```
   cd GymFlow
   dotnet restore
   dotnet tool install --global dotnet-ef   (if not already installed)
   dotnet ef migrations add InitialCreate --project GymFlow.DAL --startup-project .
   dotnet ef database update --project GymFlow.DAL --startup-project .
   ```
4. Run it:
   ```
   dotnet run
   ```
5. Open the Swagger UI at `https://localhost:xxxx/swagger`.

## Demo flow (no seed data — register first)
1. `POST /api/auth/register` → creates a Member.
2. To test Trainer/Admin routes, register a user then manually set that one row's `role` column
   to `Admin` in the database (there's no seed admin). Log in again after changing it.
3. `POST /api/auth/login` → sets the session cookie. Keep using the same client/session from here.
4. `POST /api/memberships` with `{ "plan_type": "Monthly" }` → buys a membership (also records a
   Payment automatically).
5. Log in as the Admin-turned user, `POST /api/auth/register-trainer` to create a Trainer, then
   log in as that Trainer and `POST /api/classes` to create a class.
6. Log in as the Member, `POST /api/bookings` to book it.
7. `POST /api/progress` to log weight/height — BMI is calculated automatically.
8. `GET /api/progress/summary` and `GET /api/payments/my` to see the results.

## Endpoints (14 total)
| # | Method | Route | Guard |
|---|---|---|---|
| 1 | POST | /api/auth/register | none |
| 2 | POST | /api/auth/login | none |
| 3 | POST | /api/auth/register-trainer | RoleAuthorizer("Admin") |
| 4 | POST | /api/auth/logout | SessionAuthorizer |
| 5 | POST | /api/memberships | RoleAuthorizer("Member") |
| 6 | GET | /api/memberships/my | RoleAuthorizer("Member") |
| 7 | GET | /api/classes | SessionAuthorizer |
| 8 | POST | /api/classes | RoleAuthorizer("Trainer","Admin") |
| 9 | POST | /api/bookings | RoleAuthorizer("Member") |
| 10 | GET | /api/bookings/my | RoleAuthorizer("Member") |
| 11 | DELETE | /api/bookings/{id} | RoleAuthorizer("Member") |
| 12 | POST | /api/progress | RoleAuthorizer("Member") |
| 13 | GET | /api/progress | RoleAuthorizer("Member") |
| 14 | GET | /api/progress/summary | RoleAuthorizer("Member") |
| — | GET | /api/payments/my | RoleAuthorizer("Member") |

## Honest note on things that differ from "ideal" production code, on purpose
- No custom exception classes or middleware — services just `throw new Exception("message")` and
  controllers catch it with a plain `try/catch`, same as the simple style used in the repo.

## Password hashing
Passwords are hashed with `BCrypt.Net-Next` before being saved, using a small
`GymFlow.BLL/Helpers/PasswordHasher.cs` static class (`Hash` on register, `Verify` on login).
This is the one place this project intentionally goes beyond the reference repo's own example
(which compared plain-text passwords directly) — hashing is a basic security practice, not a new
architectural pattern, so it doesn't change the 3-tier/BLL/DAL structure or any other convention.
The `users.password` column now stores the BCrypt hash (about 60 characters), never the raw password.
