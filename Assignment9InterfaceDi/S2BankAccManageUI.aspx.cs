using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BankAccManagementLib;

public partial class S2BankAccManageUI : System.Web.UI.Page
{
    /// <summary>
    /// taking user input amount
    /// using runtime polymorphism creating object of SavingAccount store it into interface reference.
    /// creating obj of BankService and pass interface reference as a parameter. and displaying result
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    protected void Display(object sender, EventArgs e)
    {
        #region
        double amt = Convert.ToInt32(TextAmt.Text);
        //Runtime Ploymorphism
        IBankAccount ib = new SavingAccount();
        //creating object of BankService class and pass interface obj as parameter
        BankService bs = new BankService(ib);
        //displaying Result
        LblDeposit.Text = ib.Desposit(amt);
        LblWithdraw.Text = ib.WithDraw(amt);
        LblInitialBal.Text = ib.CheckBalance();
        #endregion


    }
}