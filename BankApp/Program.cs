using BankApp;

var account = new BankAccount(100);

account.Deposit(50);
account.Withdraw(30);

Console.WriteLine($"Final balance: {account.Balance}");