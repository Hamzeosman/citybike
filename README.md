# CityBike


## Code analysis tool

```
dotnet build src/CityBike.Core --no-incremental -tl:off -clp:NoSummary > docs/analys-fore.txt
```
## Tests

```
dotnet test
```

## Coverage

```
dotnet test --collect:"XPlat Code Coverage"
```

HTML report (optional):

```
dotnet tool restore
dotnet reportgenerator -reports:"tests/**/coverage.cobertura.xml" -targetdir:coverage -reporttypes:Html
```
