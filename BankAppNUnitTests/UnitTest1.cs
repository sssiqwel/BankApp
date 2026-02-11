namespace BankAppNUnitTests;
using NUnit.Framework;
using BankApp;
using System;

public class BankAppNUnitTests
{
    private BankAccount _account;

    [SetUp]
    public void Setup()
    {
        _account = new BankAccount(100);
    }

    [Test]
    public void Deposit_IncreasesBalance()
    {
        _account.Deposit(50);
        Assert.That(_account.Balance, Is.EqualTo(150));
    }

    [Test]
    public void Deposit_WithZero_ShouldThrow()
    {
        Assert.Throws<ArgumentException>(() => _account.Deposit(0));
    }

    [TestCase(10)]
    [TestCase(99.99)]
    public void Withdraw_DecreasesBalance(decimal amount)
    {
        _account.Withdraw(amount);
        Assert.That(_account.Balance, Is.EqualTo(100 - amount));
    }

    [Test]
    public void Withdraw_WithNegativeAmount_ShouldThrow()
    {
        Assert.Throws<ArgumentException>(() => _account.Withdraw(-5));
    }

    [Test]
    public void IsOverdrawn_ShouldReturnFalse_WhenBalancePositive()
    {
        Assert.That(_account.IsOverdrawn(), Is.False);
    }
}
