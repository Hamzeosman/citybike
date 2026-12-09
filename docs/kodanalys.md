# Statisk kodanalys

## Verktyg och inställningar
Microsofts .NET-analysatorer med AnalysisMode All och EnableNETAnalyzers i Directory.Build.props för CityBike.Core och CityBike.Api. Utskrifterna finns i docs/core-fore.txt, docs/api-fore.txt, docs/core-efter.txt och docs/api-efter.txt.

## Före
11 unika varningar (22 rader i utskrifterna, eftersom bygget skriver varje varning två gånger): 8 i CityBike.Core och 3 i CityBike.Api.

| Regel | Antal | Var |
|---|---|---|
| CA1822 | 3 | AgeValidator.IsAdult, EmailValidator.IsValid, PriceCalculator.Calculate |
| CA1307 | 3 | EmailValidator (Contains och IndexOf utan StringComparison) |
| CA1062 | 2 | InMemoryTripRepository.Add och Save |
| CA1515 | 2 | InMemoryBikeRepository och Program |
| CA1861 | 1 | Program.cs, kundlistan i /api/admin/customers |

## Prioritering och åtgärder

Regel-id: CA1062
Var: InMemoryTripRepository.cs, Add och Save
Vad det betyder: Parametern trip används utan kontroll av att den inte är null.
Beslut: åtgärda
Åtgärd: ArgumentNullException.ThrowIfNull(trip) i båda metoderna, så att felet syns direkt med ett tydligt meddelande i stället för en NullReferenceException längre in.

Regel-id: CA1307
Var: EmailValidator.cs rad 7, 12 och 20
Vad det betyder: Strängjämförelser utan angiven jämförelsetyp.
Beslut: åtgärda
Åtgärd: StringComparison.Ordinal anges, så att tecknen jämförs exakt oberoende av språkinställningar. Beteendet är oförändrat och testerna för EmailValidator är gröna.

Regel-id: CA1515
Var: InMemoryBikeRepository.cs
Vad det betyder: En publik typ i en applikation som inte behöver vara publik.
Beslut: åtgärda
Åtgärd: Klassen är nu internal sealed, eftersom den bara används i Program.cs.

Regel-id: CA1515
Var: Program.cs, public partial class Program
Vad det betyder: Samma regel som ovan.
Beslut: undertrycka
Skäl: Program måste vara public för att WebApplicationFactory<Program> i CityBike.Api.Tests ska kunna starta API:et i integrationstesterna. Undertryckningen görs bara på den klassen med SuppressMessage och en skriftlig motivering.

Regel-id: CA1861
Var: Program.cs, Results.Ok(new[] { ... })
Vad det betyder: En konstant lista skapas på nytt vid varje anrop.
Beslut: åtgärda
Åtgärd: Listan skapas en gång när API:et startar och återanvänds i varje anrop.

Regel-id: CA1822
Var: AgeValidator, EmailValidator och PriceCalculator
Vad det betyder: Metoderna använder ingen instansdata och kan göras statiska.
Beslut: undertrycka (sänkt till suggestion i .editorconfig)
Skäl: Det är en stilfråga utan risk. Att göra metoderna statiska skulle kräva att alla tester och API:ets beroendeinjektion av PriceCalculator skrivs om. Regeln syns fortfarande som förslag i editorn.

Regel-id: CA1812 (ny efter åtgärden för CA1515)
Var: InMemoryBikeRepository.cs
Vad det betyder: En intern klass som aldrig verkar skapas.
Beslut: undertrycka
Skäl: Falskt positivt. Klassen skapas av beroendeinjektionen via AddSingleton i Program.cs, vilket analysen inte kan se. Undertryckningen görs bara på den klassen med SuppressMessage och en motivering.

## Efter
0 varningar i CityBike.Core och CityBike.Api. Fem regler åtgärdades eller motiverades i var sin commit. Testsviten är grön: 52 tester, varav 47 gröna och 5 hoppade (F1 till F3 i docs/fynd.md), och 0 röda.

## Reflektion
De mest värdefulla fynden var CA1062 och CA1307, eftersom de gör koden tydligare och säkrare utan att ändra beteendet. Det mest lärorika var att åtgärden för CA1515 utlöste en ny varning, CA1812, som visade sig vara falskt positiv eftersom analysen inte ser beroendeinjektionen. Det visar att varningar måste bedömas och inte bara tystas eller följas blint, och att varje undertryckning behöver en motivering i koden. Analysen hittar en annan typ av problem än testerna: testerna visar att koden gör rätt, medan analysen visar var koden är otydlig, ömtålig eller beror på miljön. Vi vill att analysen körs vid varje pull request i CI, så att nya varningar syns innan koden granskas.