using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FleetLogisticsSystem
{
    public class CargoTruck : Vehicle
    {
        public double MaxPayloadCapacity { get; set; }
        public CargoTruck(string id, string model, double capacity)
            : base(id, model)
        {
            MaxPayloadCapacity = capacity;
        }
        public override string ExecuteOperationalRoutine()
        {
            return $"Truck {VehicleID} verified freight. Payload Capacity: {MaxPayloadCapacity} kg.  Route telemetry updated.";
        }
    }
}
