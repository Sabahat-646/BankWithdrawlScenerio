using System;

class InsufficientBalanceException : Exception
{
    public double ShortfallAmount { get; }

    public InsufficientBalanceException(string message, double shortfall)
        : base(message)
    {
        ShortfallAmount = shortfall;
    }
}

class BankAccount
{
    public string AccountNo { get; set; }
    public double Balance { get; set; }

    public BankAccount(string accountNo, double balance)
    {
        AccountNo = accountNo;
        Balance = balance;
    }

    public void Deposit(double amount)
    {
        if (amount < 0)
            throw new ArgumentException("Deposit amount cannot be negative.");

        Balance += amount;
        Console.WriteLine("Deposit Successful.");
        Console.WriteLine("Current Balance: " + Balance);
    }

    public void Withdraw(double amount)
    {
        if (amount < 0)
            throw new ArgumentException("Withdrawal amount cannot be negative.");

        if (amount > Balance)
        {
            double shortfall = amount - Balance;
            throw new InsufficientBalanceException(
                "Insufficient Balance!", shortfall);
        }

        Balance -= amount;
        Console.WriteLine("Withdrawal Successful.");
        Console.WriteLine("Remaining Balance: " + Balance);
    }
}

class Program
{
    static void Main()
    {
        BankAccount account = new BankAccount("ACC101", 5000);

        Console.WriteLine("Current Balance: " + account.Balance);

        Console.Write("Enter Withdrawal Amount: ");
        double amount = Convert.ToDouble(Console.ReadLine());

        try
        {
            account.Withdraw(amount);
        }
        catch (InsufficientBalanceException ex)
        {
            Console.WriteLine(ex.Message);
            Console.WriteLine("You are short by: " + ex.ShortfallAmount);
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine(ex.Message);
        }
        finally
        {
            Console.WriteLine("Transaction attempt completed.");
        }
    }
}
