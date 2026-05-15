using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace S1ThroughMethodLib
{

    /// <summary>
    /// UpiPayment inherit the interface Ipayment it contain four method and create Amount property for get and instead of set i have used constructor for initializing variable.
    /// </summary>
    public class CreditCardPayment : Ipayment
    {
        //creating amount property
        double Amount { get; }
        //constructor for initialization
        #region
        public CreditCardPayment(double amount)
        {
            Amount = amount;
        } 
        public string GenerateReceipt()
        {
            return " Receipt is generated";
        }

        public string ProcessPayment()
        {
            return "Payment is Process";
        }

        public string ValidatePayment()
        {
            return "Payment is Validating";

        }
        public double CalAmount()
        {
            return Amount + (Amount * 0.02);
        }
        #endregion
    }
}
