# LoveBox.Api — setup notes

## Required configuration before running

The JWT signing key is **not** stored in source control. The app will refuse to
start until you provide one (>= 32 bytes).

### Local development (recommended: user-secrets)

```bash
cd LoveBox.Api
dotnet user-secrets init
dotnet user-secrets set "Jwt:Key" "<a-long-random-secret-at-least-32-chars>"
```

### Or via environment variable (works anywhere, incl. the server)

```bash
# Linux / server
export Jwt__Key="<a-long-random-secret-at-least-32-chars>"

# Windows PowerShell
$env:Jwt__Key="<a-long-random-secret-at-least-32-chars>"
```

Note the double underscore `Jwt__Key` maps to the `Jwt:Key` config path.

Generate a strong key, e.g.:

```bash
openssl rand -base64 48
```

## Notes

- `appsettings.json` ships with an empty `Jwt:Key` on purpose — fail closed.
- The database is **MySQL** (via the Pomelo provider). The connection string in
  `appsettings.json` is a template — set the real password via secret/env, e.g.
  `ConnectionStrings__DefaultConnection`.
- The database/tables must use the **utf8mb4** charset, or emoji in coupons and
  the SOS message will be corrupted into `????`. The connection string already
  requests `CharSet=utf8mb4`; make sure the MySQL database is created as utf8mb4:
  ```sql
  CREATE DATABASE lovebox CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
  ```

## Database migrations (required — replaces the old EnsureCreated)

Schema changes now go through EF migrations so data survives upgrades. After
restoring packages, generate the initial migration once:

```bash
cd LoveBox.Api
dotnet tool install --global dotnet-ef        # if not already installed
dotnet ef migrations add InitialCreate
```

The app calls `Database.Migrate()` on startup, so pending migrations are applied
automatically when it runs. To apply manually:

```bash
dotnet ef database update
```

> Test the first migration against a throwaway MySQL database before pointing it
> at anything real.

## Pomelo version note

`LoveBox.Api.csproj` references `Pomelo.EntityFrameworkCore.MySql`. The pinned
version may need to be bumped to whatever build currently targets your `net10.0`
SDK — if `dotnet restore` complains about the version, check nuget.org for the
latest Pomelo release compatible with your .NET version and update the
`<PackageReference>` accordingly.
