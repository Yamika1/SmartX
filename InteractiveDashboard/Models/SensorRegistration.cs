namespace InteractiveDashboard.Models
{
    public class SensorRegistration
    {
        public int Id { get; set; }

        public string? DeviceID { get; set; }

        public string? MAC_Address { get; set; }

        public string? Deployment_Location { get; set; }

        public string? Category { get; set; }

        public double SensorValue { get; set; }
    }
}