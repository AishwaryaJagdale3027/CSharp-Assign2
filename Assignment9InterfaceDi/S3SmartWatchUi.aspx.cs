using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using S3SmartWatchLib;
/// <summary>
/// example of runtime polymorphism and dependency injection, where a single class implements multiple interfaces and is injected into another class to handle functionality on a button click.
/// </summary>
public partial class S3SmartWatch : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }

    protected void Disp_click(object sender, EventArgs e)
    {
        try
        {
            //Runtime Polymorphism wit DI throgh constructor 
            INotificationService ins = new SmartWatch();
            IBluetoothWatch ibw = new SmartWatch();
            IFitnessTracker ift = new SmartWatch();
            SmartWatchDisplay sw = new SmartWatchDisplay(ins, ift, ibw);
            LblResult.Text = sw.ShowNotify() + "<br/>" + sw.ShowTracker() + "<br/>" + sw.ShowBluetoothConnection();

            #region
            //Throgh Interface with runtime polymorphism
            //IBluetoothWatch ib = new SmartWatch();
            //LblResult.Text = ib.BluetoothConnect()+"<br/>";
            //IFitnessTracker ift = new SmartWatch();
            //LblResult.Text =ift.TrackFitness()+"<br/>";
            //INotificationService inf = new SmartWatch();
            //LblResult.Text = inf.ShowsNotification()+"<br/>";
            #endregion
        }
        catch (Exception ex)
        {

            Response.Write(ex.Message);
        }
    }

    public class SmartWatchDisplay
    {
        //creating interface reference variable
        private INotificationService INotify;
        private IFitnessTracker IFitTracker;
        private IBluetoothWatch IBluetooth;

        //Creating Constructor n taking interface Reference obj/variavle as a parameter and initialize it 
        public SmartWatchDisplay (INotificationService iNotify, IFitnessTracker iFitTracker, IBluetoothWatch iBluetooth)
        {
            INotify = iNotify;
            IFitTracker = iFitTracker;
            IBluetooth = iBluetooth;
        }

        #region
        //method for show notification
        public string ShowNotify()
        {
            string str = INotify.ShowsNotification();
            return str;
           
        }
        //method for show fitness tracker
        public string ShowTracker()
        {
            
            string str1 = IFitTracker.TrackFitness();
            return str1;
         
        }
        //method for show bluetooth connection
        public string ShowBluetoothConnection()
        {

            string str2 = IBluetooth.BluetoothConnect();
            return str2;

        }
        #endregion
    }
}