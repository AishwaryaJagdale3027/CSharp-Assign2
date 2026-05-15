using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace S3SmartWatchLib
{
    //Created interface IBluetoothWatch  and define one method for  BluetoothConnect which is implemented in child class SmartWatch.
    public interface IBluetoothWatch
    {
        string BluetoothConnect();
    }  
   
}
