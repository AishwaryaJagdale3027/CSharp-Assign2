using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankAccManagementLib
{
    // SavingAccount class implements the IBankAccount interface
    public class SavingAccount : IBankAccount
    {
        //defining initial bal
        double InitialBal = 50000;
        
       //creating deposite method taking user input amount and store it into initial balance
        public string Desposit(double amount)
        {
            InitialBal += amount;
            return "Deposite Amount" + InitialBal;
        }
        // creating withdraw method
        public string WithDraw(double amount)
        {
            if(amount <= InitialBal)
            {
                InitialBal -= amount;
                return "Withdraw amount" + amount;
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
