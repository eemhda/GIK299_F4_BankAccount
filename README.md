# GIK299_F4_BankAccount

Exempelkod till föreläsning F4 i kursen GIK299 Objektorienterad programmering, Högskolan Dalarna.

Exemplet visar en första egen klass, `BankAccount`, och hur man skapar ett objekt av den i `Main`.

## Filer

| Fil | Innehåll |
|---|---|
| `BankAccount.cs` | Klassen `BankAccount` med privat fält, property, konstruktor och metoder |
| `Program.cs` | `Main` som skapar ett objekt och anropar dess metoder |

## Begrepp i exemplet

- **Klass och objekt:** `BankAccount` är ritningen. `new BankAccount("Anna", 1000m)` skapar ett objekt.
- **Privat fält:** `balance` är `private`, så det går inte att ändra saldot direkt utifrån.
- **Property:** `Owner { get; set; }` kan både läsas och ändras utifrån.
- **Konstruktor:** sätter startvärden när objektet skapas.
- **Metoder:** `Deposit` sätter in pengar och stoppar belopp som är 0 eller mindre. `GetBalance` returnerar saldot.
- **decimal:** används för pengar. `m` efter talet (`500m`) betyder att det är en `decimal`.

## Köra programmet

Öppna `GIK299_F4_BankAccount.csproj` i Visual Studio eller Rider och kör, eller kör i en terminal:

```
dotnet run
```

Förväntad utskrift:

```
Kontoägare: Anna
Saldo från start: 1000 kr
Saldo efter insättning av 500 kr: 1500 kr
Beloppet måste vara större än 0
Saldo efter försök att sätta in -200 kr: 1500 kr
Ny kontoägare: Anna Andersson
```

## Prova själv

1. Ta bort kommentarstecknen framför `account.balance = 1000000m;` i `Program.cs`. Vilket fel får du, och varför?
2. Skapa ett andra konto med en annan ägare och sätt in pengar på det. Påverkas det första kontot?
