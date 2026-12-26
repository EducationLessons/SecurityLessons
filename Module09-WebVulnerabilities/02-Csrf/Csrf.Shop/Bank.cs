namespace Csrf.Shop;

public class Bank
{
    public int Balance { get; private set; } = 1000;
    public bool IsOpen { get; private set; } = true;

    public string Transfer(string to, int amount)
    {
        Balance -= amount;
        return $"{amount} sent to {to}. New balance: {Balance}";
    }

    public string Close()
    {
        IsOpen = false;
        return "The account is closed";
    }
}
