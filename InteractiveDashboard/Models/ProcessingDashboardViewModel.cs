namespace InteractiveDashboard.Models
{
    public class ProcessingDashboardViewModel
    {
        public string LiveDevicesJson { get; set; } = "[]";
        public string HistoryJson { get; set; } = "[]";
        public string PriorityAlertsJson { get; set; } = "[]";
        public string CommandHistoryJson { get; set; } = "[]";
        public string ActiveErrorsJson { get; set; } = "[]";
        public string SuggestedActionsJson { get; set; } = "[]";

        public string? Message { get; set; }
        public string? ErrorMessage { get; set; }

        public string DeviceId { get; set; } = "";
        public string Command { get; set; } = "";
        public string PreviousValue { get; set; } = "";
        public string NewValue { get; set; } = "";
    }
}