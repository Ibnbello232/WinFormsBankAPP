using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace BankingSystem
{
    // Domain Models
    public abstract class Account
    {
        public string AccountNumber { get; protected set; }
        public string AccountHolderName { get; set; }
        public decimal Balance { get; protected set; }
        public abstract string AccountType { get; }
        public DateTime CreatedDate { get; private set; }

        protected Account(string accountNumber, string accountHolderName, decimal initialBalance = 0)
        {
            AccountNumber = accountNumber;
            AccountHolderName = accountHolderName;
            CreatedDate = DateTime.Now;
        }

        public virtual void Deposit(decimal amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Deposit amount must be positive");

            Balance += amount;
        }

        public virtual bool Withdraw(decimal amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Withdrawal amount must be positive");

            if (amount > Balance)
                return false;

            Balance -= amount;
            return true;
        }

        public virtual bool Transfer(Account targetAccount, decimal amount)
        {
            if (targetAccount == null)
                throw new ArgumentNullException(nameof(targetAccount));

            if (Withdraw(amount))
            {
                targetAccount.Deposit(amount);
                return true;
            }
            return false;
        }
    }