namespace WebApi_ProgPartone.DTOs;

public class TelemetryPacketDto
{
    public string DeviceId { get; set; } = "";
    public string MacAddress { get; set; } = "";
    public string Category { get; set; } = "";
    public double Value { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}

public class TelemetryAlertDto
{
    public string DeviceId { get; set; } = "";
    public string Message { get; set; } = "";
    public int Priority { get; set; } = 2;
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}

public class ManualCommandDto
{
    public string DeviceId { get; set; } = "";
    public string Command { get; set; } = "";
    public string PreviousValue { get; set; } = "";
    public string NewValue { get; set; } = "";
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}

public class SuggestedActionDto
{
    public string DeviceId { get; set; } = "";
    public string Title { get; set; } = "";
    public string Reason { get; set; } = "";
    public int Priority { get; set; }
}