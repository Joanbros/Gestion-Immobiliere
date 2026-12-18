using System;
using System.Collections.Generic;
using System.Text;

namespace Gestion_Immobilière.View.Utils
{
    public interface IObservable
    {
        List<IObserver> Observers { get; set; }

        void notifyObservers()
        {
            foreach (IObserver obs in Observers)
            {
                obs.update();
            }
        }
    }
}
