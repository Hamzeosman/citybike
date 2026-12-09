# CityBike

Backend för CityBike, en tjänst för uthyrning av elcyklar. Projektet består av ett .NET Web API med domänlogik för prissättning (PriceCalculator), bokning (BookingService) och resor (TripService), samt en testsvit i xUnit med Moq och integrationstester mot API:et.

## Krav
- .NET 10 SDK (kontrollera med `dotnet --version`)

## Struktur
- `src/CityBike.Core`: domänklasser och affärslogik
- `src/CityBike.Api`: Web API (minimal API)
- `tests/CityBike.Tests`: enhetstester med xUnit och Moq
- `tests/CityBike.Api.Tests`: integrationstester mot API:et med WebApplicationFactory
- `docs`: kodanalys, fynd, gränsfall och integrationstest
- `testplan.md`: testplan med testnivåer, GDPR och CE

## Bygga och starta API:et
```
git clone https://github.com/Hamzeosman/citybike.git
cd citybike
dotnet build
dotnet run --project src/CityBike.Api
```
Adressen skrivs ut i terminalen (till exempel `http://localhost:5xxx`). Exempel på endpoints:
- `GET /api/price?seconds=61` ger priset för en resa
- `GET /api/bikes/1` ger en cykel
- `GET /api/admin/customers` kräver huvudet `X-Api-Key: test-admin-key`

## Tester
Kör alla tester från roten av repot:
```
dotnet test
```
Tester som visar kända fel är markerade med Skip och beskrivs i `docs/fynd.md`.

## Kodtäckning
```
dotnet test --collect:"XPlat Code Coverage"
dotnet tool restore
dotnet reportgenerator -reports:"tests/**/coverage.cobertura.xml" -targetdir:coverage -reporttypes:Html
```

## Statisk kodanalys
Analysen körs vid varje bygge (AnalysisMode All). För att spara utskriften för Core och Api var för sig:

PowerShell (Windows):
```
dotnet build src/CityBike.Core --no-incremental -tl:off -clp:NoSummary | Out-File -Encoding utf8 docs/core-efter.txt
dotnet build src/CityBike.Api --no-incremental -tl:off -clp:NoSummary -p:BuildProjectReferences=false | Out-File -Encoding utf8 docs/api-efter.txt
```

bash (Mac/Linux):
```
dotnet build src/CityBike.Core --no-incremental -tl:off -clp:NoSummary > docs/core-efter.txt
dotnet build src/CityBike.Api --no-incremental -tl:off -clp:NoSummary -p:BuildProjectReferences=false > docs/api-efter.txt
```

Fynd, beslut och åtgärder beskrivs i `docs/kodanalys.md`.