# Finansije

Veb-aplikacija za praćenje ličnih finansija: troškova i prihoda u više valuta, sa korisničkim kategorijama i sefom za tajne troškove. U izradi su kontrolna tabla, budžeti, zajednički troškovi i AI asistent koji odgovara na pitanja o potrošnji postavljena običnim jezikom.

Projekat se radi kao diplomski rad na Fakultetu tehničkih nauka u Novom Sadu, studijski program Softversko inženjerstvo i informacione tehnologije.

## Funkcionalnosti

**Urađeno:**

- Registracija i prijava (JWT, lozinke heširane BCrypt-om)
- Unos, izmena, brisanje i pretraga transakcija, sa filterima, stranicama i zbirovima
- **Više valuta:** iznos u bilo kojoj valuti; preračunavanje u dinare po srednjem kursu NBS na dan transakcije (kursevi se keširaju u bazi)
- **Kategorije:** 16 podrazumevanih, sopstvene kategorije sa ikonicom i bojom, sakrivanje nepotrebnih kategorija, brisanje uz prebacivanje transakcija
- **Sef:** tajne kategorije i transakcije zaštićene PIN-om. Van sefa su potpuno skrivene (i iz zbirova), a u sefu se vidi stvarna ukupna potrošnja. Zaključavanje posle 5 pogrešnih pokušaja.
- Test podaci: tri demo naloga sa šest meseci realnih transakcija

**U planu:**

- Kontrolna tabla sa grafikonima i budžeti
- Grupe i zajednički troškovi (ko kome koliko duguje)
- AI asistent: pitanje običnim jezikom → SQL upit nad sopstvenim podacima, uz zaštitu Row-Level Security u PostgreSQL-u
- Skeniranje fiskalnih računa i automatska kategorizacija
- Pokretanje cele aplikacije jednom komandom kroz Docker Compose

## Tehnologije

| Deo | Tehnologija |
| --- | --- |
| Backend | .NET 10, ASP.NET Core Web API, Entity Framework Core 10 |
| Baza | PostgreSQL 17 (u Dockeru) |
| Frontend | Angular 21, Angular Material |
| Bezbednost | JWT, BCrypt |
| Kursna lista | srednji kurs NBS preko javnog Kurs API-ja (kurs.resenje.org) |

## Arhitektura

Backend je podeljen na četiri sloja (čista arhitektura):

```
backend/
├── Finansije.Domain/          # entiteti i enumeracije, bez zavisnosti
├── Finansije.Application/     # poslovna pravila, servisi, DTO-i, interfejsi
├── Finansije.Infrastructure/  # EF Core, migracije, BCrypt, JWT, kursna lista
├── Finansije.Api/             # kontroleri, autentifikacija, obrada grešaka
└── Finansije.Tests/           # testovi
frontend/                      # Angular aplikacija
docker-compose.yaml            # PostgreSQL
```

Važna pravila čuva i sama baza: CHECK ograničenja, jedinstveni indeksi, strani ključevi i generisana kolona za iznos u dinarima.

## Pokretanje

### Potrebno

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [Node.js](https://nodejs.org/) (LTS) i Angular CLI: `npm install -g @angular/cli`
- [Docker Desktop](https://www.docker.com/products/docker-desktop/)
- Alat za migracije: `dotnet tool install --global dotnet-ef --version 10.*`

### 1. Baza

U korenu projekta napravi fajl `.env` po uzoru na `.env.example`:

```
DB_USER=finansije
DB_PASSWORD=izaberi_lozinku
```

Pokreni bazu:

```bash
docker compose up -d
```

### 2. Backend

Iz foldera `backend` podesi tajne (čuvaju se van projekta, ne idu u Git):

```bash
dotnet user-secrets set "ConnectionStrings:Default" "Host=localhost;Port=5432;Database=finansije;Username=finansije;Password=izaberi_lozinku" --project Finansije.Api
dotnet user-secrets set "Jwt:Kljuc" "$(openssl rand -base64 48)" --project Finansije.Api
```

Napravi tabele, ubaci test podatke i pokreni API:

```bash
dotnet ef database update --project Finansije.Infrastructure --startup-project Finansije.Api
dotnet run --project Finansije.Api --launch-profile http -- --seed
dotnet run --project Finansije.Api --launch-profile http
```

API radi na `http://localhost:5105`.

### 3. Frontend

Iz foldera `frontend`:

```bash
npm install
ng serve
```

Aplikacija je na `http://localhost:4200`. Zahtevi ka `/api` prosleđuju se backendu preko `proxy.conf.json`.

### Demo nalozi

| Email | Profil |
| --- | --- |
| milos@finansije.test | student: strane valute, svoja kategorija, tajna kategorija |
| ana@finansije.test | zaposlena: plata, kredit, putovanje u evrima |
| marko@finansije.test | malo podataka, sakrivena kategorija |

Lozinka za sve naloge: `Demo12345!`

## Autor

Miloš Milosavljević, SV80/2022
Fakultet tehničkih nauka, Univerzitet u Novom Sadu
