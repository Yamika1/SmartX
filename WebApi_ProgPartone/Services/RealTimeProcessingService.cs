using WebApi_ProgPartone.DTOs;

namespace WebApi_ProgPartone.Services;

public class RealTimeProcessingService
{
    private readonly Queue<TelemetryPacketDto> _telemetryQueue = new();

    private readonly PriorityQueue<TelemetryAlertDto, int>
        _priorityQueue = new();

    private readonly Stack<ManualCommandDto> _commandHistory = new();

    private readonly Dictionary<string, TelemetryPacketDto>
        _liveDevices = new(StringComparer.OrdinalIgnoreCase);

    private readonly SortedDictionary<DateTime,
        List<TelemetryPacketDto>> _readingHistory = new();

    private readonly HashSet<string> _activeErrors =
        new(StringComparer.OrdinalIgnoreCase);

    private readonly object _telemetryLock = new();
    private readonly object _priorityLock = new();
    private readonly object _commandLock = new();
    private readonly object _devicesLock = new();
    private readonly object _historyLock = new();
    private readonly object _errorsLock = new();

    public void EnqueueTelemetry(TelemetryPacketDto packet)
    {
        lock (_telemetryLock)
        {
            _telemetryQueue.Enqueue(packet);
        }

        string category = packet.Category ?? "";

        if (category.Contains(
                "moisture", StringComparison.OrdinalIgnoreCase)
            && packet.Value < 20)
        {
            EnqueueAlert(new TelemetryAlertDto
            {
                DeviceId = packet.DeviceId,
                Message = $"Critical moisture level: {packet.Value}%",
                Priority = 1,
                Timestamp = packet.Timestamp
            });
        }
        else if (category.Contains(
                     "power", StringComparison.OrdinalIgnoreCase)
                 && packet.Value > 1000)
        {
            EnqueueAlert(new TelemetryAlertDto
            {
                DeviceId = packet.DeviceId,
                Message = $"Critical power reading: {packet.Value}",
                Priority = 1,
                Timestamp = packet.Timestamp
            });
        }
    }

    public void EnqueueAlert(TelemetryAlertDto alert)
    {
        lock (_priorityLock)
        {
            _priorityQueue.Enqueue(alert, alert.Priority);
        }
    }

    public TelemetryAlertDto? ProcessNextAlert()
    {
        lock (_priorityLock)
        {
            if (_priorityQueue.TryDequeue(
                    out var alert, out _))
            {
                return alert;
            }

            return null;
        }
    }

    public TelemetryPacketDto? ProcessNextTelemetry()
    {
        TelemetryPacketDto? packet;

        lock (_telemetryLock)
        {
            if (!_telemetryQueue.TryDequeue(out packet))
            {
                return null;
            }
        }

        lock (_devicesLock)
        {
            _liveDevices[packet.MacAddress] = packet;
        }

        lock (_historyLock)
        {
            if (!_readingHistory.TryGetValue(
                    packet.Timestamp, out var readings))
            {
                readings = new List<TelemetryPacketDto>();
                _readingHistory[packet.Timestamp] = readings;
            }

            readings.Add(packet);
        }

        return packet;
    }

    public IReadOnlyList<TelemetryPacketDto> GetLiveDevices()
    {
        lock (_devicesLock)
        {
            return _liveDevices.Values.ToList();
        }
    }

    public TelemetryPacketDto? FindLiveDevice(string macAddress)
    {
        lock (_devicesLock)
        {
            return _liveDevices.TryGetValue(
                macAddress, out var device)
                ? device
                : null;
        }
    }

    public IReadOnlyList<TelemetryPacketDto> GetHistory()
    {
        lock (_historyLock)
        {
            return _readingHistory
                .SelectMany(entry => entry.Value)
                .ToList();
        }
    }

    public void RecordManualCommand(ManualCommandDto command)
    {
        lock (_commandLock)
        {
            _commandHistory.Push(command);
        }
    }

    public ManualCommandDto? UndoLastCommand()
    {
        lock (_commandLock)
        {
            if (_commandHistory.Count == 0)
            {
                return null;
            }

            return _commandHistory.Pop();
        }
    }

    public void AddActiveError(string errorKey)
    {
        lock (_errorsLock)
        {
            _activeErrors.Add(errorKey);
        }
    }

    public void ResolveActiveError(string errorKey)
    {
        lock (_errorsLock)
        {
            _activeErrors.Remove(errorKey);
        }
    }

    public IReadOnlyList<string> GetActiveErrors()
    {
        lock (_errorsLock)
        {
            return _activeErrors.OrderBy(x => x).ToList();
        }
    }

    public IReadOnlyList<SuggestedActionDto> GetSuggestedActions()
    {
        var suggestions = new List<SuggestedActionDto>();

        foreach (var packet in GetLiveDevices())
        {
            string category = packet.Category ?? "";

            if (category.Contains(
                    "moisture", StringComparison.OrdinalIgnoreCase)
                && packet.Value < 20)
            {
                suggestions.Add(new SuggestedActionDto
                {
                    DeviceId = packet.DeviceId,
                    Title = "Inspect moisture levels",
                    Reason = $"Reading is {packet.Value}%, below 20%.",
                    Priority = 1
                });
            }

            if (category.Contains(
                    "temperature", StringComparison.OrdinalIgnoreCase)
                && packet.Value > 40)
            {
                suggestions.Add(new SuggestedActionDto
                {
                    DeviceId = packet.DeviceId,
                    Title = "Investigate high temperature",
                    Reason = $"Reading is {packet.Value}, above 40.",
                    Priority = 2
                });
            }

            if (category.Contains(
                    "power", StringComparison.OrdinalIgnoreCase)
                && packet.Value > 1000)
            {
                suggestions.Add(new SuggestedActionDto
                {
                    DeviceId = packet.DeviceId,
                    Title = "Investigate power spike",
                    Reason = $"Reading is {packet.Value}, above 1000.",
                    Priority = 1
                });
            }
        }

        return suggestions
            .OrderBy(x => x.Priority)
            .ToList();
    }

    public IReadOnlyList<TelemetryAlertDto> GetPendingAlerts()
    {
        lock (_priorityLock)
        {
            return _priorityQueue.UnorderedItems
                .Select(item => item.Element)
                .OrderBy(alert => alert.Priority)
                .ThenBy(alert => alert.Timestamp)
                .ToList();
        }
    }

    public IReadOnlyList<ManualCommandDto> GetCommandHistory()
    {
        lock (_commandLock)
        {
            return _commandHistory.ToList();
        }
    }
}