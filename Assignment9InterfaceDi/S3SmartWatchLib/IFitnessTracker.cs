using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace S3SmartWatchLib
{
    //Created interface IFitnessTracker and define one method for Tracking fitness which is implemented in child class SmartWatch
    public interface IFitnessTracker  
    {
        string TrackFitness();
    }
}
