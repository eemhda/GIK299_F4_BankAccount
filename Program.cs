// ============================================================================
// GIK299 – F4: BankAccount
// Startpunkt för programmet. Main visar hur man skapar ett objekt av klassen
// BankAccount och anropar dess metoder.
// ============================================================================

namespace GIK299_F4_BankAccount;

class Program
{
    static void Main(string[] args)
    {
        // Instansiera ett objekt: new anropar konstruktorn
        BankAccount account = new BankAccount("Anna", 1000m);

        Console.WriteLine($"Kontoägare: {account.Owner}");
        Console.WriteLine($"Saldo från start: {account.GetBalance()} kr");

        // Anropa metoden Deposit på objektet
        account.Deposit(500m);
        Console.WriteLine($"Saldo efter insättning av 500 kr: {account.GetBalance()} kr");

        // Ett ogiltigt belopp stoppas av valideringen i Deposit
        account.Deposit(-200m);
        Console.WriteLine($"Saldo efter försök att sätta in -200 kr: {account.GetBalance()} kr");

        // Owner har set, så den kan ändras utifrån
        account.Owner = "Anna Andersson";
        Console.WriteLine($"Ny kontoägare: {account.Owner}");

        // Det här går INTE, eftersom balance är privat:
        // account.balance = 1000000m;
    }
}
