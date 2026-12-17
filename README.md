# NetMicroservicesDemo

Jednoduché demo mikroslužeb v .NET 8: oddělený identity provider, který vydává JWT, a služba, která je tímto tokenem chráněná.

## Architektura

| Služba | Port | Úloha |
|---|---|---|
| `IdentityProvider` | 5238 | Přihlášení (`POST /api/auth/login`), vydává JWT. Uživatele si dohledá v UserBOService. |
| `UserBOService` | 5008 | Uložiště uživatelů v paměti (`GET /api/appUser`, `GET /api/appUser/{email}`). |
| `OrderBOService` | 5159 | Objednávky v paměti (`GET /api/order`). Vyžaduje platný JWT. |

Sdílené knihovny:
- `Interfaces` – společná rozhraní (`IAppUser`, `IOrder`).
- `KeyProvider` – čte podpisové klíče z proměnných prostředí `IDP_KEY` a `IDP_INTERNAL_KEY`.

```
klient ──login──▶ IdentityProvider ──▶ UserBOService
   │                   │ vydá JWT
   └──Bearer JWT──▶ OrderBOService (ověří podpis a vydavatele)
```

## Požadavky

- .NET 8 SDK (nebo novější, projekty cílí na `net8.0`)
- Volitelně Visual Studio 2022 a [Bruno](https://www.usebruno.com/) pro testovací požadavky

## Spuštění

Je potřeba spustit **všechny tři** služby. Klíče se předávají přes proměnné prostředí, které jsou nastavené v profilu `http` v `Properties/launchSettings.json` každé služby.

### Visual Studio
Otevřete `NetMicroservicesDemo.sln` a vyberte spouštěcí konfiguraci **Run MicroServices** (soubor `NetMicroservicesDemo.slnLaunch.user`).

### Příkazová řádka
Každá služba ve vlastním terminálu a **vždy s profilem `http`**, jinak se nenastaví klíče a služba skončí chybou `Environment variable 'IDP_KEY' is not set.`

```
cd MicroServices/UserBOService   && dotnet run --launch-profile http
cd MicroServices/IdentityProvider && dotnet run --launch-profile http
cd MicroServices/OrderBOService  && dotnet run --launch-profile http
```

## Vyzkoušení

Požadavky jsou připravené i v Brunu (složka `.bruno`). Stejné věci pomocí curl:

```
# 1) bez tokenu -> 401
curl -i http://localhost:5159/api/order

# 2) přihlášení -> vrátí JWT
curl -X POST http://localhost:5238/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{"email":"student@example.com"}'

# 3) s tokenem -> 200 a seznam objednávek
curl http://localhost:5159/api/order -H "Authorization: Bearer <TOKEN>"
```

## Známá zjednodušení (záměrně, je to demo)

Tyto body se hodí jako podklad pro diskusi nebo cvičení pro studenty.

- **Přihlášení nekontroluje heslo.** Stačí libovolný e-mail a uživatel se při prvním dotazu sám založí. `PasswordHash` je vždy prázdný.
- **UserBOService není chráněná.** IdentityProvider ji sice volá s „interním" JWT, ale služba ho neověřuje, takže `GET /api/appUser` funguje i bez tokenu. Interní klíč `IDP_INTERNAL_KEY` tak zatím nemá žádný efekt. Dobré cvičení: doplnit ověření tokenu.
- **Klíče jsou v repozitáři** (`launchSettings.json`). V reálném nasazení patří do úložiště tajemství (user-secrets, Key Vault apod.).
- **Adresy a porty jsou napevno v kódu** (např. `http://localhost:5008` v `AuthController`), žádná service discovery.
- **Data jsou jen v paměti**, po restartu služby zmizí.
- **Jen HTTP**, bez TLS.
