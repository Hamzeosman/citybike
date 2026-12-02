# Integrationstest: administratörsfunktionen kräver nyckel

## Syfte
Testet GetAdminCustomers_WithoutKey_ReturnsUnauthorized visar att kundlistan i adminfunktionen inte kan hämtas utan giltig nyckel. Det motsvarar testfall T11 från lektion 1 och belägger kravet att obehöriga inte ska komma åt kunduppgifter, kopplat till GDPR Art. 32 och Art. 5.1 f samt avvikelse A4 och A5 (R4).

## Förutsättningar
API:et (CityBike.Api) startas i en testserver i samma process med WebApplicationFactory, utan databas eller andra systemdelar. Cykeldata kommer från InMemoryBikeRepository, och kundlistan är hårdkodad med två testkunder.

## Anrop
GET /api/admin/customers utan huvudet X-Api-Key. Som jämförelse skickar testet GetAdminCustomers_WithKey_ReturnsOk samma anrop med huvudet X-Api-Key: test-admin-key.

## Förväntat resultat
Anropet utan nyckel ska ge statuskoden 401 Unauthorized och ingen kunddata. Anropet med rätt nyckel ska ge 200 OK. När nyckeln i Program.cs ändrades blev testet med nyckel rött, vilket visar att testerna verkligen kontrollerar skyddet.

## Hur det körs
Kör dotnet test tests/CityBike.Api.Tests från roten av repot. Svaret ska visa total: 5; failed: 0; succeeded: 5, och för att köra bara det här testet används dotnet test tests/CityBike.Api.Tests --filter "FullyQualifiedName~WithoutKey".