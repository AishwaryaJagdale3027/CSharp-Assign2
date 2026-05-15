using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace S3SmartWatchLib
{
    /// <summary>
    /// Multi - Interface Implementation so inherit three interface IBluetoothwatch , IfitnessTracker and InotificationService 
    /// </summary>
    public class SmartWatch : IBluetoothWatch, IFitnessTracker, INotificationService
    {
        public string BluetoothConnect()
        {
            return "Bluetooth Connected";
        }

        public string ShowsNotification()
        {
            return "Show Notification";
        }

        public string TrackFitness()
        {
            return " TrackFitness";
        }
    }
}
