using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankAccManagementLib
{
    public interface IBankAccount
    { 
        // created Interface IBankAccount and in that define three methods for deposit and withdraw taking user input amount
        string Desposit(double amount);
        string WithDraw(double amount);
        string CheckBalance();
    }
}
