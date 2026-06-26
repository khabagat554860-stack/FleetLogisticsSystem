using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FleetLogisticsSystem
{
    public abstract class Vehicle
    {
        private string vehicleID;
        private bool isEngineActive;
        protected string modelName;
        public string VehicleID
        {
            get { return vehicleID; }
            set { vehicleID = value; }
        }
        public bool IsEngineActive
        {
            get { return isEngineActive; }
            set { isEngineActive = value; }
        }
        public string ModelName
        {
            get { return modelName; }
            set { modelName = value; }
        }
        public Engine Engine { get; set; }
        public List<CargoItem> CargoItems { get; set; }
        public Vehicle(string id, string model)
        {
            VehicleID = id;
            ModelName = model;
            Engine = new Engine(200, "Diesel");
            CargoItems = new List<CargoItem>();
        }
        public abstract string ExecuteOperationalRoutine();
    }
}
