using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using S1ThroughMethodLib;

/// <summary>
/// In this frontend i have used three ways 
/// 1.interface used with runtime ploymorphism.  
/// 2.Dependency Injection Through Method
/// 3.Dependency Injection Through throughconstructor.
/// </summary>

public partial class S1ThroughMethod : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    protected void Payment_Click(object sender, EventArgs e)
    {
        try
        {
            #region
            //normal interface used with runtime Polymorphism

            //double amt = Convert.ToInt32(TextAmount.Text);
            //Ipayment ip = new CreditCardPayment(amt);
            //ip.GenerateReceipt();
            //ip.ProcessPayment();
            //ip.ValidatePayment();
            //ip.CalAmount();

            //display result in method
            //LblResult.Text = "GenerateReceipt " + ip.GenerateReceipt() + "<br/>" + "ProcessPayment " + ip.ProcessPayment() + "<br/>" + "ValidatePayment() " + ip.ValidatePayment() + "<br/>" + "CalAmount() " + ip.CalAmount();

            //DI Through Method
            //double amt = Convert.ToInt32(TextAmount.Text);
            //Ipayment ip = new CreditCardPayment(amt);
            //FetchPayment fm = new FetchPayment();
            //fm.GetAmount(ip);


            //DI Through Constructor
            double amt = Convert.ToInt32(TextAmount.Text);
            Ipayment ip = new CreditCardPayment(amt);
            FetchPayment fm = new FetchPayment(ip);
            fm.GetAmount();

            #endregion

        }
        catch (Exception ex)
        {
            Response.Write(ex.Message);
        }
        

    }

    public class FetchPayment
    {
        #region
        //public void GetAmount(Ipayment payment)
        //{
        //    //di Throgh method
        //    string str = payment.ProcessPayment();
        //    HttpContext.Current.Response.Write(str + ("<br/>"));
        //    string str1 = payment.GenerateReceipt();
        //    HttpContext.Current.Response.Write(str1 + ("<br/>"));
        //    string str2 = payment.ValidatePayment();
        //    HttpContext.Current.Response.Write(str2 + ("<br/>"));

        //}
        #endregion

        //Di through constructor
        private readonly Ipayment Payment;
        public FetchPayment (Ipayment payment)
        {
            Payment = payment;
        }

        public void GetAmount()
        {
            #region
            string str = Payment.ProcessPayment();
            HttpContext.Current.Response.Write(str + ("<br/>"));

            string str1 = Payment.GenerateReceipt();
            HttpContext.Current.Response.Write(str1 + ("<br/>"));

            string str2 = Payment.ValidatePayment();
            HttpContext.Current.Response.Write(str2 + ("<br/>"));
            #endregion

        }



    }

}
