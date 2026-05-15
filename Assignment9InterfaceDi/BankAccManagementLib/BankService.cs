using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankAccManagementLib
{
    /// <summary>
    /// This code defines a BankService class that uses constructor-based dependency injection to work with any implementation of the IBankAccount interface.
    /// The constructor accepts an IBankAccount object and stores it in a private field.
    ///The service then exposes methods(DispDeposit, DispWithdrawAmount, DispInitialBalance) that calls to the corresponding interface methods (Deposit, Withdraw, CheckBalance).
    /// </summary>
    public class BankService
    {
        // creating interface var of interface IBankAccount 
        private IBankAccount IBankAcc;

        //creating Constructor and passing interface var as a parameter 
        public BankService(IBankAccount iBankAcc)
        {
            IBankAcc = iBankAcc;
        }
        //creating method 
        #region
        public string DispDeposit(double amount)
        {
            return IBankAcc.Desposit(amount);
        }
        public string DispWithdrawAmount(double amount)
        {
            return IBankAcc.WithDraw(amount);
        }
        public string DispInitialBalance()
        {
            return IBankAcc.CheckBalance();
        }
        #endregion
    }
}
