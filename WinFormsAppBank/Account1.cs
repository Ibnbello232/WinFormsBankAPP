using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace BankingApp
{
    // Abstract base class for accounts
    public abstract class Account
    {
        public long AccountNumber { get; private set; }
        public string AccountName { get; private set; }
        public string UserName { get; private set; }
        public decimal Balance { get; protected set; }
        public int Pin { get; private set; }
        public string AccountType { get; private set; } // "Saving" or "Current"

        protected Account(long accountNumber, string accountName, string userName, decimal balance, int pin, string accountType)
        {
            AccountNumber = accountNumber;
            AccountName = accountName;
            UserName = userName;
            Balance = balance;
            Pin = pin;
            AccountType = accountType;
        }

        public virtual void Deposit(decimal amount)
        {
            if (amount > 0)
                Balance += amount;
        }

        public virtual bool Withdraw(decimal amount, int pin)
        {
            if (Pin == pin && amount > 0 && Balance >= amount)
            {
                Balance -= amount;
                return true;
            }
            return false;
        }

        public virtual bool Transfer(Account recipient, decimal amount, int pin)
        {
            if (Withdraw(amount, pin))
            {
                recipient.Deposit(amount);
                return true;
            }
            return false;
        }

        public decimal GetBalance()
        {
            return Balance;
        }
    }
}