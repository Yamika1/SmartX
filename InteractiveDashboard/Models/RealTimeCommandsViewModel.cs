namespace InteractiveDashboard.Models
{
    public class RealTimeCommandsViewModel
    {
        public List<StreamDevice> Devices { get; set; } = new();

        public List<SensorReading> Readings { get; set; } = new();
    }

}