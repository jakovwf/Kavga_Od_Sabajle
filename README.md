# Game

Unity klijent, ASP.NET Core server (SignalR), PostgreSQL, RabbitMQ.

## Potrebno

Docker Desktop (ili Docker Engine), .NET 10 SDK, Unity Hub + ista LTS verzija kod svih, Git i Git LFS.

## Lokalno pokretanje

    git lfs install
    cp .env.example .env.local        # promeniti lozinke
    docker compose --env-file .env.local up -d --build

- API: http://localhost:8080
- Provera baze i brokera: http://localhost:8080/health
- RabbitMQ panel: http://localhost:15672

Gasenje: `docker compose --env-file .env.local down` (sa `-v` brise i bazu).
Lozinka baze i brokera vazi od prvog pokretanja.

## Unity setup (jednom)

1. Unity Hub -> New project -> 2D, i napraviti ga u privremenom folderu.
2. Prekopirati `Assets`, `Packages` i `ProjectSettings` u `client/` (spojiti `Assets`).
3. Edit -> Project Settings -> Editor: Version Control = Visible Meta Files, Asset Serialization = Force Text.
4. Instalirati NuGetForUnity (https://github.com/GlitchEnzo/NuGetForUnity), pa preko njega
   paket `Microsoft.AspNetCore.SignalR.Client`.
5. U sceni napraviti prazan GameObject, dodati `ServerConnectionTest` i pritisnuti Play.
   U konzoli treba da pise `pong: Unity`.
6. Commit-ovati i `.meta` fajlove.

## Render

- Web Service, Runtime: Docker
- Root Directory: prazno; Dockerfile Path: `server/Dockerfile`; Docker Build Context: `.`
- Auto-Deploy na push u `main`
- Environment:
  - `DATABASE_URL` = Internal Database URL iz Render Postgres-a (ista regija kao servis)
  - `RABBITMQ_URL` = AMQP URL iz CloudAMQP-a (`amqps://...`)
- Provera: `https://<servis>.onrender.com/health`

Napomena: besplatan Render Postgres istice 30 dana posle kreiranja.
