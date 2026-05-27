# Mpihub.Bff

.NET 8 Minimal API BFF skeleton with:
- Keycloak (OIDC) for identity only
- Workspace-based multi-tenancy via `/w/{slug}`
- PostgreSQL via EF Core (Npgsql)

## Quick start

### 1) Infrastructure (Postgres + Keycloak)

```bash
cd Mpihub.Bff/docker
docker compose up
```

### 2) Configure Keycloak

- Open Keycloak: `http://localhost:8080` (admin/admin)
- Create realm: `myrealm`
- Create confidential client: `bff`
- Set redirect URIs: `http://localhost:5000/*`
- Copy client secret to `Mpihub.Bff/appsettings.json` (`Keycloak:ClientSecret`)

### 3) Run migrations

```bash
dotnet tool install --global dotnet-ef
cd Mpihub.Bff

dotnet ef migrations add Initial -o Data/Migrations

dotnet ef database update
```

### 4) Run the API

```bash
cd Mpihub.Bff

dotnet run
```

### 5) Try endpoints

- Login: `GET /auth/login?returnUrl=/api/me`
- Me: `GET /api/me`
- Workspaces: `GET /api/workspaces`
- Workspace channels: `GET /w/{slug}/api/channels`

> Note: `/w/{slug}/*` endpoints require that the logged-in user is a member of that workspace in DB (`WorkspaceMembers`).

## Notes

- Keycloak is used only for authentication and stable user identity via `sub`.
- Workspace membership and per-workspace roles are stored in Postgres.
