using System;
using System.Collections.Generic;
using System.Text;

namespace BankAccount.Tests
{
    [TestClass()]
    public class AccountTests
    {
        [TestMethod()]
        public void Deposit_ValidAmount_IncreasesBalance()
        {
            var account = new Account { AccountNumber = "1234-ABCDE" };
            var result = account.Deposit(100m);
            Assert.AreEqual(100m, result);
            Assert.AreEqual(100m, account.Balance);
        }

        [TestMethod()]
        public void Deposit_NonPositiveAmount_ThrowsArgumentOutOfRangeException()
        {
            var account = new Account { AccountNumber = "1234-ABCDE" };
            Assert.Throws<ArgumentOutOfRangeException>(() => account.Deposit(0));
            Assert.Throws<ArgumentOutOfRangeException>(() => account.Deposit(-50));
        }

        [TestMethod()]
        public void Withdraw_ValidAmount_DecreasesBalance()
        {
            var account = new Account { AccountNumber = "1234-ABCDE" };
            account.Deposit(200m);
            var result = account.Withdraw(50m);
            Assert.AreEqual(150m, result);
            Assert.AreEqual(150m, account.Balance);
        }

        [TestMethod()]
        public void Withdraw_NonPositiveAmount_ThrowsArgumentOutOfRangeException()
        {
            var account = new Account { AccountNumber = "1234-ABCDE" };
            account.Deposit(100m);
            Assert.Throws<ArgumentOutOfRangeException>(() => account.Withdraw(0));
            Assert.Throws<ArgumentOutOfRangeException>(() => account.Withdraw(-10));
        }

        [TestMethod()]
        public void Withdraw_AmountGreaterThanBalance_ThrowsArgumentOutOfRangeException()
        {
            var account = new Account { AccountNumber = "1234-ABCDE" };
            account.Deposit(100m);
            Assert.Throws<ArgumentOutOfRangeException>(() => account.Withdraw(150m));
        }

        [TestMethod()]
        public void AccountNumber_SetAndGet_WorksCorrectly()
        {
            var account = new Account { AccountNumber = "4321-ZYXWV" };
            Assert.AreEqual("4321-ZYXWV", account.AccountNumber);
        }

        [TestMethod()]
        [DataRow("1234-ABCDE")]
        [DataRow("4321-ZyxWv")]
        [DataRow("0000-aaaaa")]
        public void AccountNumber_ValidFormat_DoesNotThrow(string validAccountNumber)
        {
            var account = new Account { AccountNumber = validAccountNumber };
            Assert.AreEqual(validAccountNumber, account.AccountNumber);
        }

        [TestMethod()]
        [DataRow("")]
        [DataRow(null)]
        [DataRow("123-ABCDE")]
        [DataRow("12345-ABCDE")]
        [DataRow("1234-ABCDEF")]
        [DataRow("abcd-ABCDE")]
        [DataRow("1234-12345")]
        public void AccountNumber_InvalidFormat_ThrowsArgumentException(string invalidAccountNumber)
        {
            Assert.Throws<ArgumentException>(() => new Account { AccountNumber = invalidAccountNumber });
        }
    }
}
