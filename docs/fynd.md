# Fynd

## F1: Resan sparas som avslutad trots att betalningen misslyckas
Regel: T5
Hittat av: Hamze Osman
Allvar: Hög
Status: stängd
Beskrivning: När betalningen misslyckas returneras PaymentFailed, men resan har redan fått sluttid och pris. Ett nytt försök ger därför AlreadyEnded i stället för att ta betalt, så kunden kan aldrig debiteras för resan.
Tester: EndTrip_PaymentFails_TripIsNotSavedAsEnded och EndTrip_PaymentFailsThenSucceeds_SecondAttemptCompletes i TripServiceT5Tests (markerade med Skip).
Fix: Commit #e579edda777994060868cc1fda39649676ca3f59

## F2: Undantag från betaltjänsten ger krasch i stället för PaymentFailed
Regel: T5 (tolkning: ett undantag från betaltjänsten räknas som en misslyckad betalning)
Hittat av: Hamze Osman, efter granskningskommentar från Edvin Fogelström
Allvar: Hög
Status: stängd
Beskrivning: Om IPaymentClient.Charge kastar ett undantag, till exempel när betaltjänsten inte svarar, fångas det inte i TripService utan går vidare till anroparen. Kunden får inget tydligt besked, och eftersom resan redan har sparats som avslutad (F1) står den kvar som avslutad men obetald.
Tester: EndTrip_PaymentClientThrows_ReturnsPaymentFailedAndTripIsNotEnded i TripServiceT5Tests (markerat med Skip).
Fix: Commit #51e3d5c895d6a30007f55838093fec2799e4b882

## F3: Sluttid före starttid ger inte InvalidTrip
Regel: T6
Hittat av: Edvin Fogelström
Allvar: Hög
Status: stängd
Beskrivning: Om klockan visar en tid före resans starttid returnerar EndTrip inte InvalidTrip. TripService räknar ut ett pris från en negativ varaktighet, sparar resan som avslutad och debiterar kunden.
Tester: EndTrip_StopTimeBeforeStartTime_ReturnsInvalidTrip och EndTrip_StopTimeBeforeStartTime_DoesNotSaveOrCharge i TripServiceT6Tests (markerade med Skip).
Fix: Commit #5c8aa0f878555032cd4b8edf2604294de25bf230

## F4: Påbörjad sekund över en minut räknas ej som påbörjad minut
Regel: T3
Hittat av: Joel Lindström
Allvar: Medel
Status: stängd
Beskrivning: En påbörjad sekund på en påbörjad minut (t.ex 60.1 sekunder) ska räknas som en ny påbörjad minut och debitera för två minuter. På grund av att TripService trunkerar tiden till heltal genom type casting och utan någon avrundning så räknas inte decimaltecknen med.
Tester: EndTrip_PartialSecondStarted_CountsAsNewStartedMinute