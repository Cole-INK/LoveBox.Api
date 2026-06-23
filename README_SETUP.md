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
- Local SQLite database files (`*.db`) are git-ignored and must never be committed.
- This branch keeps SQLite. The MySQL migration (Pomelo provider, utf8mb4 for
  emoji, EF migrations replacing EnsureCreated) is a separate, deliberate change.
