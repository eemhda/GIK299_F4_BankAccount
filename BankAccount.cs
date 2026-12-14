// ============================================================================
// GIK299 – F4: BankAccount
// Klassen BankAccount beskriver ett bankkonto. Saldot ligger i ett privat fält
// så att det bara kan ändras via klassens egna metoder.
// ============================================================================

namespace GIK299_F4_BankAccount;

public class BankAccount
{
    // Privat fält: går inte att nå utanför klassen
    private decimal balance;

    // Property med get och set: kan läsas och ändras utifrån
    public string Owner { get; set; }

    // Konstruktor: körs när ett nytt objekt skapas med new
    public BankAccount(string owner, decimal startBalance)
    {
        Owner = owner;
        balance = startBalance;
    }

    // Sätter in pengar på kontot. Beloppet måste vara större än 0.
    public void Deposit(decimal amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Beloppet måste vara större än 0");
            return;
        }

        balance += amount;
    }

    // Returnerar saldot, eftersom fältet balance är privat
    public decimal GetBalance()
    {
        return balance;
    }
}
