# TaskTracker API — Database First

Database First twin of [TaskTracker](../TaskTracker) — same domain, same layered
architecture (Controllers -> Services -> Repositories -> EF Core -> SQL Server),
same tests. The only real difference is how the `Models`/`Data` layer is produced:
`dotnet ef dbcontext scaffold` against an existing database, instead of hand-written
entities + `dotnet ef migrations add`.

See `docs/superpowers/specs/2026-09-01-tasktracker-dbfirst-design.md` in the
original repo for the full design rationale.

## What's different from the Code First original

- `Models/Project.cs`, `Models/TaskItem.cs`, `Models/Comment.cs`, `Data/AppDbContext.cs`
  are scaffolder-generated, not hand-written — no `Migrations/` folder here; the
  database is the source of truth, not the code.
- The scaffolder names `Project`'s collection navigation `TaskItems` (after the
  target entity's plural), not the original's hand-picked `Tasks`.
- `TaskItem.Status` comes back as a plain `string` — the scaffolder can't infer the
  original's `TaskItemStatus` enum + `HasConversion<string>()` intent from the raw
  `nvarchar` column. `TaskItemService` does the `string <-> TaskItemStatus`
  conversion by hand instead.
- The scaffolder also can't reproduce C# property initializers — `Project.CreatedAt`
  and `Comment.CreatedAt` come back with no default (unlike the original's
  `= DateTime.UtcNow`), since a plain `datetime2` column carries no such intent.
  `ProjectService`/`CommentService` set `CreatedAt = DateTime.UtcNow` explicitly at
  creation time instead of relying on an entity-level default.

## Running locally

Uses the same `tasktracker-sql` Docker container as the original repo, with its own
database (`TaskTrackerDbFirst`) so the two apps never share data:

1. Start the database (skip if already running for the original repo):
   ```bash
   docker run -e "ACCEPT_EULA=1" -e "MSSQL_SA_PASSWORD=YourStrong!Passw0rd" \
     -p 1433:1433 --name tasktracker-sql -d mcr.microsoft.com/azure-sql-edge
   ```
2. Build `TaskTrackerDbFirst`'s schema by applying the **original** repo's
   migrations to it (from a checkout of `TaskTracker` next to this repo):
   ```bash
   cd ../TaskTracker && dotnet ef database update --project TaskTracker.Api --startup-project TaskTracker.Api \
     --connection "Server=localhost,1433;Database=TaskTrackerDbFirst;User Id=sa;Password=YourStrong!Passw0rd;TrustServerCertificate=True;"
   ```
   Then re-scaffold here if the schema ever changes:
   ```bash
   dotnet ef dbcontext scaffold \
     "Server=localhost,1433;Database=TaskTrackerDbFirst;User Id=sa;Password=YourStrong!Passw0rd;TrustServerCertificate=True;" \
     Microsoft.EntityFrameworkCore.SqlServer \
     --project TaskTracker.Api --startup-project TaskTracker.Api \
     --output-dir Models --context-dir Data --context AppDbContext \
     --no-onconfiguring --force
   ```
3. Run the API:
   ```bash
   dotnet run --project TaskTracker.Api
   ```
   Listens on `http://localhost:5266` (`https://localhost:7389`) — distinct from
   the original's `5166`/`7289`, so both can run side by side.

## Running tests

```bash
dotnet test
```
