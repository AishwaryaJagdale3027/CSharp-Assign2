using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace S3SmartWatchLib
{
    //Created interface InotificationService  and define one method for  ShowsNotification which is implemented in child class SmartWatch
    public interface INotificationService
    {
        string ShowsNotification();
    }
}
