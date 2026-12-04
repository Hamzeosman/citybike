# Fynd

## F1: Resan sparas som avslutad trots att betalningen misslyckas
Regel: T5
Hittat av: Hamze Osman
Allvar: Hög
Status: öppen
Beskrivning: När betalningen misslyckas returneras PaymentFailed, men resan har redan fått sluttid och pris. Ett nytt försök ger därför AlreadyEnded i stället för att ta betalt, så kunden kan aldrig debiteras för resan.
Tester: EndTrip_PaymentFails_TripIsNotSavedAsEnded och EndTrip_PaymentFailsThenSucceeds_SecondAttemptCompletes i TripServiceT5Tests (markerade med Skip).