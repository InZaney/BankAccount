using System;
using System.Collections.Generic;
using System.Text;

namespace BankAccount
{
    /// <summary>
    /// Represents an individual bank account
    /// </summary>
    public class Account
    {
        /// <summary>
        /// AccountNumbers must start with 4 digits followed by a dash and then 5 characters (A - Z) not case sensitive
        /// </summary>
        public required string AccountNumber { get; set; }

        /// <summary>
        /// The current balance of the account
        /// </summary>
        public decimal Balance { get; private set; }

        /// <summary>
        /// Deposit money into the account and returns the new balance
        /// </summary>
        /// <param name="amount">Amount to deposit. Must be a positive value</param>
        /// <returns>The updated account balance after the deposit</returns>
        public decimal Deposit (decimal amount)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(amount);

            Balance += amount;
            return Balance;
        }

        /// <summary>
        /// Withdraw money from the account and returns the new balance
        /// </summary>
        /// <param name="amount">Amount to withdraw. Must be a positive value</param>
        /// <returns>The updated account balance after the withdrawal</returns>
        public decimal Withdraw (decimal amount)
        {
            if (amount <= 0 || amount > Balance)
            {
                throw new ArgumentOutOfRangeException(nameof(amount), "Cannot withdraw negative or more than current balance");
            }

            Balance -= amount;
            return Balance;
        }
    }
}
