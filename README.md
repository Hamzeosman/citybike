# CityBike


## Code analysis tool
These commands run full builds of CityBike.Core and CityBike.Api separately (skipping project-reference rebuilds on Api) and save each project's compiler and code-analysis warnings to its own log file under /docs.

```
dotnet build src/CityBike.Core --no-incremental -tl:off > docs/core-fore.txt
dotnet build src/CityBike.Api --no-incremental -tl:off -p:BuildProjectReferences=false > docs/api-fore.txt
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
