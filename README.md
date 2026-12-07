# Kavga do sabajle

Kompetitivna party igra kartama za 3–6 igrača, smeštena u kafanu. Dizajn i okvirna arhitektura: [`Documents/AIPS.md`](Documents/AIPS.md).

| Deo | Tehnologija |
|---|---|
| Klijent | Unity 6 LTS (C#), SignalR klijent preko NuGetForUnity |
| Server | ASP.NET Core (.NET 10), SignalR hub `/hubs/game` |
| Baza | PostgreSQL 17, EF Core + Npgsql |
| Broker | RabbitMQ 4 (RabbitMQ.Client) |
| Testovi | xUnit v3 |
| Deploy | Docker Compose na Ubuntu serveru, GitHub Actions + self-hosted runner |

## Struktura

```
client/                 Unity projekat (pravi se kroz Unity Hub, vidi dole)
  Assets/Scripts/       skripte klijenta
  Assets/Plugins/Shared Game.Domain.dll i Game.Contracts.dll (kopira ih server build; nije u git-u)
server/Game.slnx
  Game.Api              ulazna tačka: SignalR hub, /health, DI; ovde radi i persistence BackgroundService
  Game.Application      slučajevi korišćenja, interfejsi repozitorijuma i izdavača događaja
  Game.Domain           pravila igre (netstandard2.1, bez zavisnosti, deli se sa Unity-jem)
  Game.Contracts        poruke/DTO (netstandard2.1, deli se sa Unity-jem)
  Game.Persistence      EF Core entity model + Data Mapper (odvojen od domenskog modela)
  Game.Messaging        RabbitMQ
  Game.Tests            xUnit
Documents/              dizajn i arhitekturni dokumenti
```

Zavisnosti: `Api → Application, Persistence, Messaging, Contracts`; `Persistence → Application, Domain`;
`Messaging → Application, Contracts`; `Application → Domain, Contracts`. `Domain` i `Contracts` ne zavise ni od čega.

Deljene biblioteke su `netstandard2.1` sa `LangVersion 9.0`, pa u njima nema C# 10+ sintakse
(file-scoped namespace, `global using`, `record struct`...). Tako kod koji prođe build radi i u Unity-ju.

## Potrebno

- .NET 10 SDK
- Docker Desktop (Windows/macOS) ili Docker Engine (Linux)
- Git i Git LFS (`git lfs install`, jednom po računaru)
- Unity Hub i **ista** Unity 6 LTS verzija kod svih (vidi `client/ProjectSettings/ProjectVersion.txt` kad projekat postoji)

## Lokalno pokretanje

```bash
git lfs install
cp .env.example .env            # promeni lozinke (samo slova i brojevi)
docker compose up -d --build
```

- API: http://localhost:8080
- Provera baze i brokera: http://localhost:8080/health. Odgovor je `{"status":"Healthy","checks":{"postgres":"Healthy","rabbitmq":"Healthy"}}`, a kad nešto ne radi, HTTP 503.
- RabbitMQ panel: http://localhost:15672 (korisnik i lozinka iz `.env`)
- Postgres: `localhost:5432`

Baza i broker su vezani samo za `127.0.0.1`. Ako je port 8080 zauzet, u `.env` postavi `API_PORT=18080`.

Gašenje: `docker compose down`. Uz `-v` se brišu i podaci. Lozinke važe od prvog pokretanja: posle promene u `.env`
treba obrisati volumene (`docker compose down -v`).

### Server bez Docker-a (debug iz IDE-a)

Postgres i RabbitMQ iz Docker-a, a API iz Rider-a, VS-a ili terminala:

```powershell
docker compose up -d postgres rabbitmq
$env:DATABASE_URL = "postgresql://kavga:<lozinka>@localhost:5432/kavga"
$env:RABBITMQ_URL = "amqp://kavga:<lozinka>@localhost:5672/"
dotnet run --project server/Game.Api --urls http://localhost:8080
```

`DATABASE_URL` prima oba oblika: `Host=...;Username=...` i `postgresql://user:pass@host:port/db?sslmode=require`.

### Build i testovi

```bash
cd server
dotnet build Game.slnx
dotnet test --solution Game.slnx
```

Debug build kopira `Game.Domain.dll` i `Game.Contracts.dll` u `client/Assets/Plugins/Shared/`, ako `client/Assets` postoji.
**Pre prvog otvaranja Unity-ja pokreni `dotnet build`**, a posle svake izmene u Domain/Contracts ponovo.

## Unity setup (jednom)

1. **Unity Hub** → Installs → instaliraj dogovorenu Unity 6 LTS verziju.
2. Unity Hub → New project → šablon *2D (URP)* (ili dogovoreni), projekat napravi u **privremenom** folderu
   (Hub ne pravi projekat u folderu koji nije prazan).
3. Zatvori Unity i prekopiraj `Assets/`, `Packages/` i `ProjectSettings/` iz privremenog foldera u `client/`.
   `Assets` spoji sa postojećim (`client/Assets/Scripts` već postoji). Zatim u Hub-u: Add → Add project from disk → `client/`.
4. Edit → Project Settings:
   - **Version Control** → Mode: **Visible Meta Files**
   - **Editor** → Asset Serialization → Mode: **Force Text**
   - **Player** → Other Settings → Api Compatibility Level: **.NET Standard 2.1**
   - **Player** → Resolution and Presentation → **Run In Background** uključen (da veza ne pukne kad prozor nije u fokusu)
5. **NuGetForUnity**: Window → Package Manager → `+` → *Install package from git URL…* →
   `https://github.com/GlitchEnzo/NuGetForUnity.git?path=/src/NuGetForUnity`
6. **SignalR klijent**: NuGet → Manage NuGet Packages → potraži `Microsoft.AspNetCore.SignalR.Client` → Install.
   Paketi idu u `client/Assets/Packages/` (nije u git-u). U git ide `packages.config`, a NuGetForUnity
   kod ostalih sam vraća pakete pri otvaranju projekta.
7. U terminalu: `dotnet build server/Game.slnx`, da se pojave DLL-ovi u `Assets/Plugins/Shared`.
8. U sceni napravi prazan GameObject, dodaj mu `ServerConnectionTest` i pritisni Play (server mora da radi).
   U konzoli treba da piše `pong: Unity`.
9. Commit-uj `Packages/`, `ProjectSettings/` i sve `.meta` fajlove. Dogovorite se ko radi u kojoj sceni,
   jer se scene teško spajaju.

Slike, zvuk, fbx i fontovi idu kroz Git LFS (`.gitattributes`).

## Server (Ubuntu): jednokratna priprema

### 1. Docker

```bash
curl -fsSL https://get.docker.com | sudo sh
sudo usermod -aG docker $USER      # zatim se odjavi i ponovo prijavi
docker compose version
```

### 2. Tajne

```bash
mkdir -p ~/kavga
nano ~/kavga/.env                  # isti format kao .env.example, sa pravim lozinkama
chmod 600 ~/kavga/.env
```

`API_PORT` na serveru ostavi na `8080`, jer deploy proverava `http://localhost:8080/health`.

### 3. GitHub Actions runner kao servis

GitHub → repo → Settings → Actions → Runners → *New self-hosted runner* → Linux x64. Komande sa te stranice
pokreni kao **isti korisnik koji je u `docker` grupi**, u npr. `~/actions-runner`:

```bash
./config.sh --url https://github.com/<vlasnik>/<repo> --token <TOKEN>   # sa GitHub stranice
sudo ./svc.sh install $USER
sudo ./svc.sh start
sudo ./svc.sh status
```

Runner pokreće kod iz repoa na serveru, pa repo drži **privatnim**. Ako je javan, uključi
Settings → Actions → *Require approval for all outside collaborators*.
Deploy workflow se pokreće samo na push u `main`, nikad na pull request.

### 4. Tailscale

Tailscale daje privatnu mrežu između članova tima i servera (SSH, RabbitMQ panel, baza), bez otvaranja portova.

```bash
curl -fsSL https://tailscale.com/install.sh | sh
sudo tailscale up --ssh            # prijava preko linka; --ssh omogućava Tailscale SSH
tailscale ip -4                    # 100.x.y.z
```

- API: `http://<tailscale-ip>:8080`, ili javni IP ako je 8080 otvoren u firewall-u
- RabbitMQ panel i Postgres su samo na `127.0.0.1` servera: `ssh -L 15672:localhost:15672 -L 5432:localhost:5432 <korisnik>@<tailscale-ip>`

Pažnja: portovi koje objavljuje Docker zaobilaze `ufw`. Ako API treba da bude dostupan samo kroz Tailscale,
postavi `API_PORT=<tailscale-ip>:8080` u `~/kavga/.env` i promeni adresu u health koraku u `deploy.yml`.

## CI/CD

- **`ci.yml`**, na svaki push i pull request: restore, build, testovi, provera compose fajlova, `docker build`.
- **`deploy.yml`**, na push u `main`: testovi na `ubuntu-latest`, pa na self-hosted runneru
  `docker compose -p kavga -f docker-compose.yml -f docker-compose.prod.yml --env-file ~/kavga/.env up -d --build`
  i provera `curl http://localhost:8080/health`.

Ručno na serveru (isto što radi deploy):

```bash
docker compose -p kavga -f docker-compose.yml -f docker-compose.prod.yml --env-file ~/kavga/.env up -d --build
docker compose -p kavga -f docker-compose.yml -f docker-compose.prod.yml --env-file ~/kavga/.env logs -f api
```

## Pravila

- `.env` fajlovi i lozinke nikad ne idu u git (samo `.env.example`).
- Server je autoritativan: klijent predlaže poteze, server ih validira.
- Pravila igre idu u `Game.Domain`, testiraju se u `Game.Tests` i ne zavise od Unity-ja ni od mreže.
