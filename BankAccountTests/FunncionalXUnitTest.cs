using System;
using System.Collections.Generic;
using System.Text;

namespace BankApp.xUnitTests
{
    internal class FunncionalXUnitTest
    {

        public void FullTransactionScenario_ShouldWorkCorrectly()
        {
            var account = new BankAccount(100);

            account.Deposit(50);
            account.Withdraw(30);
            account.Withdraw(20);

            Assert.Equal(100, account.Balance);
        }
    }
}
