# Gränsfall i PriceCalculator

## Värden jag testar
- 0 sekunder: 10 kr, bara upplåsningsavgiften enligt P1 eftersom ingen minut har påbörjats.
- 1 sekund: 12,50 kr, en påbörjad minut enligt P2.
- 59 sekunder: 12,50 kr, fortfarande en påbörjad minut, precis före gränsen.
- 60 sekunder: 12,50 kr, exakt en hel minut, alltså fortfarande en minut och inte två.
- 61 sekunder: 15 kr, två påbörjade minuter, precis efter gränsen.
- 120 sekunder: 15 kr, exakt två hela minuter.
- 121 sekunder: 17,50 kr, tre påbörjade minuter, precis efter nästa gräns.
- 5 760 sekunder (96 minuter): 250 kr, 10 + 96 × 2,50 blir exakt taket i P3.
- 5 761 sekunder: 250 kr, 97 påbörjade minuter skulle ge 252,50 kr men taket i P3 gäller.
- -1 sekund: ArgumentOutOfRangeException, en negativ tid är ogiltig och ska ge fel.

## Varför de är intressanta
- 0 och 1 sekund testar den nedre gränsen, alltså övergången från ingen påbörjad minut till en.
- 59, 60 och 61 sekunder ligger precis före, på och efter minutgränsen i P2, och det var där avrundningsfelet fanns.
- 120 och 121 sekunder visar att avrundningen fungerar för fler minuter än den första.
- 5 760 och 5 761 sekunder ligger på och precis efter den punkt där taket i P3 tar över.
- -1 sekund är det minsta ogiltiga värdet, precis under den giltiga gränsen 0.