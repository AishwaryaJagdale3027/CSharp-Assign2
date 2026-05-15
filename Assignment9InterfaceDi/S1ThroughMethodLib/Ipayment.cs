using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace S1ThroughMethodLib
{
    /// <summary>
    /// i have created interface Ipayment  and define 4 methods that are implemented in child class.
    /// </summary>
    public interface Ipayment
    {
        string ValidatePayment();
        string ProcessPayment();
        string GenerateReceipt();
        double CalAmount();
    }
}
