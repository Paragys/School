using System;

namespace BankAccountDemo
{
    internal class BankAccount
    {
        public decimal Balance { get; private set; }

        public BankAccount(decimal startingBalance)
        {
            Balance = startingBalance;
        }

        public void Withdraw(decimal amount)
        {
            if (amount <= 0)
            {
                throw new ArgumentException("Withdrawal amount must be greater than zero.", nameof(amount));
            }

            if (amount > Balance)
            {
                throw new InvalidOperationException("Insufficient funds");
            }

            Balance -= amount;
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            BankAccount account = new BankAccount(200);
            decimal[] attempts = { 50, 500, -10 };

            foreach (decimal amount in attempts)
            {
                Console.WriteLine($"Trying to withdraw {amount:C}");
                try
                {
                    account.Withdraw(amount);
                    Console.WriteLine("Withdrawal successful.");
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine($"Invalid amount: {ex.Message}");
                }
                catch (InvalidOperationException ex)
                {
                    Console.WriteLine($"Transaction declined: {ex.Message}");
                }
                finally
                {
                    Console.WriteLine($"Balance: {account.Balance:C}\n");
                }
            }
        }
    }
}