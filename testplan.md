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
T1 
* public void EndTrip_UnknownTrip_ReturnsTripNotFoundAndDoesNotCharge()
* public void EndTrip_UnknownTrip_DoesNotSaveTrip()

T2 
* public void EndTrip_AlreadyEnded_ReturnAlreadyEndedAndNotCharged()
T3 
* public void TripService_PartialSecondStarted_CountAsNewSecondStart
  (double partialStartedSecond, double expectedPriceAsDouble)

* public void TripService_LongTrip_PriceIsCappedAt250(double partialStartedSecond)

T4 
*  public void EndTrip_PaymentSucceeds_SavesEndedTripWithPrice

T5
* public TripServiceT5Tests()
* public void EndTrip_PaymentFails_ReturnsPaymentFailed()
* public void EndTrip_PaymentFails_TripIsNotSavedAsEnded()
* public void EndTrip_PaymentFailsThenSucceeds_SecondAttemptCompletes()
* public void EndTrip_PaymentFails_ChargesCustomerExactlyOnceWithCorrectAmount()
* public void EndTrip_PaymentClientThrows_ReturnsPaymentFailedAndTripIsNotEnded()

T6 
* public void EndTrip_StopTimeBeforeStartTime_ReturnsInvalidTrip(int minutesAfterStart)
* public void EndTrip_StopTimeBeforeStartTime_DoesNotSaveOrCharge(int minutesAfterStart)


## Miljö och data
Testerna kan köras lokalt eller genom en pipeline på github, krävs att det blir godkända för att mergas in.
Vi använder ej riktigt data, alla personuppgifter är påhittade.
## Roller och tidplan
Under dessa dagar har alla i grupp x skrivit egna tester. Alla i gruppen har agerat som programmare och även kodgranskat varandras pr.
## Regelverk
Vi har diskuterat i grupp vilka GDPR regler som vi måste lägga extra vikt på. I detta repot behandlar vi inga känsliga uppgifter så det är mindre tänkvärt, men viktigt att inse vart det skulle kunna vara aktuellt i framtida projekt. Vi har strävat efter hög kodstandard med stränga reviews på samtliga PRs, detta för att säkerställa att krav som skulle ingå i en CE-märkning är tänkt på.

## Kriterier för klart
Projektet följer en acceptabel mapp struktur, samt har relevanta tekniska dokument för att göra det enklare för framtida utvecklare att sätta sig in i projektet.
Alla tester går igenom, alla fynd är åtgärdade. Vi har uppnått en line coverage på 92% och en branch coverage på 72% enligt verktyget dotnetreportgenerator som vi ansåg var tillräckligt för detta projekt. Eftersom teckningen var hyfsat bra och att vi har tester på det som skulle kunna orsaka mest skada uppfyller det våra kriterier för att vara klart.