using Xunit;
using BankApp;

namespace BankApp.xUnitTests
{
    public class BankAccountTests
    {
        [Fact]
        public void Constructor_WithValidBalance_ShouldSetBalance()
        {
            var account = new BankAccount(100);
            Assert.Equal(100, account.Balance);
        }

        [Fact]
        public void Constructor_WithNegativeBalance_ShouldThrowException()
        {
            Assert.Throws<ArgumentException>(() => new BankAccount(-10));
        }

        [Theory]
        [InlineData(50)]
        [InlineData(0.01)]
        public void Deposit_WithValidAmount_ShouldIncreaseBalance(decimal amount)
        {
            var account = new BankAccount(100);
            account.Deposit(amount);

            Assert.Equal(100 + amount, account.Balance);
        }

        [Fact]
        public void Withdraw_WithValidAmount_ShouldDecreaseBalance()
        {
            var account = new BankAccount(100);
            account.Withdraw(40);

            Assert.Equal(60, account.Balance);
        }

        [Fact]
        public void Withdraw_WithTooLargeAmount_ShouldThrowException()
        {
            var account = new BankAccount(100);

            Assert.Throws<InvalidOperationException>(() => account.Withdraw(200));
        }
    }
}
