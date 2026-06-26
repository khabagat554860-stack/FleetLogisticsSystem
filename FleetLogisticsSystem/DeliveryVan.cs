using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FleetLogisticsSystem
{
    public class DeliveryVan : Vehicle
    {
        public bool HasRefrigeration { get; set; }
        public DeliveryVan(string id, string model, bool refrigeration)
            : base(id, model)
        {
            HasRefrigeration = refrigeration;
        }
        public override string ExecuteOperationalRoutine()
        {
            return $"Van {VehicleID} monitored climate. Refrigeration:  {HasRefrigeration}.  Delivery completed.";
        }
    }
}
