# Testplan: CityBike TripService

## Syfte och omfattning
Syftet med citybike tripservice är att ge användare möjlighet att planera och genomföra cykelturer i staden på ett effektivt och användarvänligt sätt. Testplanen omfattar funktionalitet, prestanda, säkerhet och användarupplevelse.
## Risker. 5 högst
| Risk | S | K | Värde | 
|-------------------------------|---|---|-------|
| Kund blir debiterad två eller mer gånger för samma resa | 3 | 3 | 9 |
| Batteriet tar slut under en resa | 4 | 2 | 8 |
| Dataläcka | 4 | 5 | 20 |
| Kunded undviker betalning | 2 | 2 | 4 |
| Oförutsebar händelse vi missade i testen | 3 | 2 | 6 |
## Testnivåer och verktyg
.NET SDK
xUnit
Moq
dotnet-reportgenerator-globaltool

Enhetstest
Integrationstest
Systemtest
## Spårbarhet (T1 till T6)
## Miljö och data
## Roller och tidplan
## Regelverk
## Kriterier för klart