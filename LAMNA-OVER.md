# Överlämning

Skriv kort, som till en kollega. Punktform går bra.

## Ärende 1: Buggen
**Vad var orsaken?**
- Orsaken till buggen var att AddItem i CartService skapade en ny rad vid varje anrop, även när produkten redan fanns i varukorgen.
- Så med andra ord skapades en ny rad varje gång användaren lade till ytterligare 1 styck av en specifik produkt.
- Lagerkontrollen i Checkout jämför varje rad för sig mot lagret. Om någon lade till 3 st på en gång stoppades det av if-satsen,
men inte om de lades till 1 åt gången, eftersom varje rad då klarade kontrollen var för sig.


**Hur rättade du den, och varför på just det sättet?**
- Jag ändrade i AddItem så att ifall en produkt redan finns i varukorgen och användaren lägger till samma produkt, så antalet på den befintliga raden i stället för att en ny rad skapas.
Då är det alltid en rad per produkt och lagerkontrollen jämför rätt total.
- Jag valde att göra det på detta sättet eftersom en varukorg med dubbletter i sig kan bli missvisande, både för systemet och för användaren. 
- Jag skrev också ett test som lägger samma produkt i korgen tre gånger och kontrollerar att utcheckningen misslyckas och att lagret är orört


## Ärende 2: Rabattkoder
**Vilka antaganden gjorde du?**
- Rabatterna är antigen procent eller fast belopp.
- Rabatterna gäller varorna (subtotal), inte frakten.
- Frakten räkns på subtotalen före rabatt, så att kunden inte tappar fri frakt (över 500kr) på grund av rabatt.
- Koden ska anges vid utcheckning och koden skiljer inte på stora eller små bokstäver
- Rabatten kan aldrig bli större än vad varorna kostar, så det exempelvis inte blir "-800kr att betala".
- En ogiltlig kod ger felmeddelande och ingen order skapas, så användaren inte tror att rabatten har gått igenom och lagersaldos påverkas inte.
- Rabattkoderna ligger hårdkodade just nu, precis som produkterna. 

**Vad byggde du?**
- Ny modell `DiscountCode` med typ (procent eller fast belopp) och värde.
- Tre koder i `Store`: JUL20 (20 %), KALLE-ANKA-KL15 (15 %) och LUSSEKATT50 (50 kr).
- `Checkout` tar en valfri rabattkod, validerar den innan något ändras (lager, order) och sparar kod och rabattbelopp på ordern.
- Checkout-endpointen tar emot `discountCode` i body. Anrop utan body fungerar som förut.
- Tre tester: procentkod syns på ordern (med gemener), ogiltig kod rör inte lagret, fast rabatt kapas vid subtotalen.

## Vad hann du inte, eller valde bort?
- Utgångsdatum och max antal användningar per rabattkod (om det önskas) prioriterade jag inte
- Att kombinera olika rabattkoder, hur de skulle funka.

## Vad märkte du i koden?
Något du tycker är bra, något som ser konstigt ut eller som du skulle ändra, och en fråga du skulle vilja ställa till den som skrev koden.


- Bra: Tydlig uppdelning i koden
- Konstigt: Saknar inloggning för admin. Såg att det låg under TODO, men just nu kan vem som helst ändra priser osv. 
- Fråga: Ska lagret reserveras när något läggs i varukorgen, eller räcker det att kontrollera vid köp? I dag kan två kunder ha samma sista produkt i korgen, och bara en av dem får köpa.

## AI och andra hjälpmedel
Vad använde du till exempel ChatGPT, Copilot eller Google till? Var det något förslag du valde bort?
- Jag använde Claude som bollplank och hjälp: att hitta orsaken till lagerbuggen, förslag på hur rättningen och testerna kunde se ut, och hjälp med Git-kommandon.
- Jag valde bort förslag som att ändra andra delar i koden så att den skulle bli mer "verklighetstrogen". Jag upplevde att AI ville lösa ALLA problem och inte bara det jag bad om.

## Tid
Ungefär hur lång tid lade du totalt?
Ungefär 90 minuter, då inklusive tråkigt git-strul jag stötte på som tog ca 15 min att lösa. Men det är sånt som ingår har jag förstått!
