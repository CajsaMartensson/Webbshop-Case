# Synergy-case: Din första vecka på jobbet

Välkommen! Tänk dig att du precis har börjat på ett litet företag som säljer mobiltillbehör på nätet. Du har fått tillgång till backend för webbshoppen och dina två första ärenden.

**Tid:** ungefär 75 minuter. Lägg inte mer än 90. Det är helt okej att inte hinna allt. Det viktiga är att du skriver vad du valde att göra och varför.

**AI-verktyg är tillåtna**, precis som på ett riktigt jobb. Skriv bara ärligt vad du använde dem till (se steg 4).

---

## Kom igång (5 min)

Du behöver .NET 8 SDK.

```bash
dotnet test                              # kör testerna, alla ska gå igenom
dotnet run --project src/Webbshop.Api    # startar API:et
```

Filen `Webbshop.http` innehåller färdiga anrop som du kan köra direkt i Visual Studio, Rider eller VS Code (med tillägget REST Client). Du kan också använda Postman eller curl.

**Så hänger koden ihop** (allt ligger i `src/Webbshop.Api`):

| Fil | Vad den gör |
|---|---|
| `Program.cs` | Alla endpoints |
| `Services/CartService.cs` | Varukorgen |
| `Services/OrderService.cs` | Utcheckning och order |
| `Data/Store.cs` | Data i minnet (ingen riktig databas) |
| `tests/Webbshop.Tests` | Befintliga tester |

---

## Dina uppgifter

Gör dem i den här ordningen. Läs ärendena i `ARENDEN.md`.

1. **Ärende 1: Buggen** (ca 25 min). Hitta orsaken och rätta den.
2. **Skriv ett test** (ca 10 min) som visar att buggen är rättad och inte kommer tillbaka.
3. **Ärende 2: Rabattkoder** (ca 30 min). Bygg funktionen. Kravet är inte helt tydligt, precis som i verkligheten. Gör egna antaganden och skriv ner dem.
4. **Lämna över** (ca 10 min). Fyll i `LAMNA-OVER.md`.

**Använd Git som du brukar.** Committa när det känns naturligt, med meddelanden som förklarar vad du gjort. Vi tittar på historiken också.

---

## Skicka in

Välj ett av sätten:
- Ladda upp projektet till ett **publikt GitHub-repo** och skicka länken.
- Eller **zippa hela mappen, inklusive den dolda mappen `.git`**, och skicka zip-filen.

## Vad händer sen

1. **Videosamtal med bedömaren (ca 20 min).** Du får tre korta frågor om din egen kod. Svara med egna ord. Det finns inga kuggfrågor, vi vill bara höra hur du tänker. I slutet av samtalet får du en kommentar på koden, ungefär som i en kodgranskning.
2. **Förbättringsrundan.** Du rättar det som kommentaren gäller och pushar en commit inom ett dygn.
3. **Din profil.** Synergy skriver en profil på en sida utifrån bedömningen. Profilen är din: du läser och godkänner den innan den visas för något företag.

Lycka till!
