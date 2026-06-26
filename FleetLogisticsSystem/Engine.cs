using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FleetLogisticsSystem
{
     public class Engine
    {
        public int Horsepower { get; set; }
        public string FuelType { get; set; }

        public Engine(int horsepower, string fuelType)
        {
            Horsepower = horsepower;
            FuelType = fuelType;
        }
    }
}
