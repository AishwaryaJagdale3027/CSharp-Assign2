using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankAccManagementLib
{
    //  CurrentAccount class inherit the IBankAccount interface
    public class CurrentAccount :IBankAccount
    {
        //creating Amount property
        double InitialBal = 50000;
        double OverDraftLimit = 75000;
        double Amount { get; }
        //Initialize Amount in Constructor
        public CurrentAccount(double amount)
        {
            Amount = amount;
        }
        //creating deposite method taking user input amount and store it into initial balance
        public string Desposit(double amount)
        {
            InitialBal += Amount;
            return "Deposite Amount" + InitialBal;
        }
        // creating withdraw method
        public string WithDraw(double amount)
        {
            if (Amount <= InitialBal || Amount <= OverDraftLimit)
            {
                InitialBal -= amount;
                return "Withdraw amount" + Amount;
            }
            else
            {
                return "Insufficient Balance for withdraw or cannot withdraw more than Initial balance ";
            }
        }
        // creating method for checking balance
        public string CheckBalance()
        {
            return "Check Balance " + InitialBal;
        }
    }
}

