public class Debt
{
    private double balance;
    private double InterestRate;
    public Debt(double b, double i)
    {
        balance = b;
        InterestRate = i;
    }

    public void PrintBalance()
    {
        Console.WriteLine(balance);
    }
    public void WaitOneYear()
    {
        balance += balance * InterestRate;
    }
}