namespace FleetLogisticsSystem
{
    public partial class Form1 : Form
    {
        List<Vehicle> fleet = new List<Vehicle>();
        public Form1()
        {
            InitializeComponent();
        }

        private void btnInitialize_Click(object sender, EventArgs e)
        {
            fleet.Clear();
            ListBox1.Items.Clear();

            fleet.Add(new CargoTruck("CT001", "Volvo FH", 12000));
            fleet.Add(new CargoTruck("CT002", "Scania R500", 15000));

            fleet.Add(new DeliveryVan("DV001", "Ford Transit", true));
            fleet.Add(new DeliveryVan("DV002", "Toyota HiAce", false));

            foreach (Vehicle vehicle in fleet)
            {
                ListBox1.Items.Add(vehicle.VehicleID + " - " + vehicle.ModelName);
            }
        }

        private void btnRun_Click(object sender, EventArgs e)
        {
            rtbLog.Clear();

            foreach (Vehicle vehicle in fleet)
            {
                vehicle.IsEngineActive = true;

                string result = vehicle.ExecuteOperationalRoutine();

                rtbLog.AppendText(result + Environment.NewLine);
            }
        }
    }
}
