# CityBike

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
