using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab4
{

    public interface IONavigationStrategy
    {
        double EvaulateTimeTravelled(double Distance);
    }

    public class CarTravelStrategy: IONavigationStrategy
    {
        public double EvaulateTimeTravelled(double Distance)
        {
            return Distance / 60.0;
        }
    }

    public class WalkTravelStrategy : IONavigationStrategy
    {
        public double EvaulateTimeTravelled(double Distance)
        {
            return Distance / 5.0;
        }
    }

    public class Navigation
    {
        private IONavigationStrategy strategy;


        public void SetStrategy(IONavigationStrategy strategy)
        {
            this.strategy = strategy;
        }

        public double EvaulateTime(double Distance)
        {
            return strategy.EvaulateTimeTravelled(Distance);
        }
    }

    internal class Strategy
    {
        


    }
}
