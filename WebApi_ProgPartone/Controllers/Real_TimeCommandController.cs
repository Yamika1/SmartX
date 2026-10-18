using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApi_ProgPartone.Data;
using WebApi_ProgPartone.Models;
using WebApi_ProgPartone.Models.Entities;
using WebApi_ProgPartone.Services;
using WebApi_ProgPartone.DTOs;

namespace WebApi_ProgPartone.Controllers
{
    [Route("api/RealTimeCommand")]
    [ApiController]
    public class RealTimeCommandController : ControllerBase
    {
        private readonly ApplicationDbContext _dbContext;
        private readonly RealTimeProcessingService _processingService;

        public RealTimeCommandController(
            ApplicationDbContext dbContext,
            RealTimeProcessingService processingService)
        {
            _dbContext = dbContext;
            _processingService = processingService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllDevices()
        {
            var devices = await _dbContext.StreamDevices.ToListAsync();
            return Ok(devices);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetDeviceById(string id)
        {
            var device = await _dbContext.StreamDevices
                .FirstOrDefaultAsync(d => d.Id == id);

            if (device == null)
            {
                return NotFound();
            }

            return Ok(device);
        }

        [HttpPost]
        public async Task<IActionResult> AddSensor(
            [FromBody] AddStreamDeviceDTO addStreamDevice)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            var duplicate = await _dbContext.StreamDevices
                .AnyAsync(d =>
                    d.StreamDeviceId == addStreamDevice.StreamDeviceId ||
                    d.Device == addStreamDevice.Device);

            if (duplicate)
            {
                return Conflict(
                    "A device with this device ID or MAC address already exists.");
            }

            var device = new StreamDevice
            {
                Id = Guid.NewGuid().ToString(),
                StreamDeviceId = addStreamDevice.StreamDeviceId,
                Name = addStreamDevice.Name,
                Zone = addStreamDevice.Zone,
                Category = addStreamDevice.Category,
                Device = addStreamDevice.Device,
                Reading = addStreamDevice.Reading,
                IsOn = false
            };

            _dbContext.StreamDevices.Add(device);
            await _dbContext.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetDeviceById),
                new { id = device.Id },
                device);
        }

        [HttpPost("device-data")]
        public async Task<IActionResult> AddDeviceData(
            [FromBody] AddSensorReadingDto addSensorReading)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            if (string.IsNullOrWhiteSpace(addSensorReading.Device))
            {
                return BadRequest("Device is required.");
            }

            var device = await _dbContext.StreamDevices
                .FirstOrDefaultAsync(d =>
                    d.Device == addSensorReading.Device);

            if (device == null)
            {
                return NotFound(
                    $"Device '{addSensorReading.Device}' was not found.");
            }

            if (!device.IsOn)
            {
                return BadRequest(
                    "This sensor is OFF. Turn it ON before submitting readings.");
            }

            device.Reading = addSensorReading.Reading;

            var timestamp = DateTime.UtcNow;

            _dbContext.sensorReadings.Add(new SensorReading
            {
                Device = device.Device,
                Reading = addSensorReading.Reading,
                Timestamp = timestamp
            });

            await _dbContext.SaveChangesAsync();

            var packet = new TelemetryPacketDto
            {
                DeviceId = device.StreamDeviceId,
                MacAddress = device.Device,
                Category = device.Category,
                Value = addSensorReading.Reading,
                Timestamp = timestamp
            };

            _processingService.EnqueueTelemetry(packet);

            return Ok(new
            {
                message = "Reading saved and queued for processing.",
                device,
                timestamp = packet.Timestamp
            });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateDevice(
            string id,
            [FromBody] UpdateStreamDeviceDTO updateDeviceDto)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            var device = await _dbContext.StreamDevices
                .FirstOrDefaultAsync(d => d.Id == id);

            if (device == null)
            {
                return NotFound();
            }

            var duplicate = await _dbContext.StreamDevices
                .AnyAsync(d =>
                    d.Id != id &&
                    (d.StreamDeviceId == updateDeviceDto.StreamDeviceId ||
                     d.Device == updateDeviceDto.Device));

            if (duplicate)
            {
                return Conflict(
                    "Another device already uses this device ID or MAC address.");
            }

            device.StreamDeviceId = updateDeviceDto.StreamDeviceId;
            device.Name = updateDeviceDto.Name;
            device.Zone = updateDeviceDto.Zone;
            device.Category = updateDeviceDto.Category;
            device.Device = updateDeviceDto.Device;
            device.Reading = updateDeviceDto.Reading;

            await _dbContext.SaveChangesAsync();

            return Ok(device);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDevice(string id)
        {
            var device = await _dbContext.StreamDevices
                .FirstOrDefaultAsync(d => d.Id == id);

            if (device == null)
            {
                return NotFound();
            }

            _dbContext.StreamDevices.Remove(device);
            await _dbContext.SaveChangesAsync();

            return NoContent();
        }

        [HttpGet("readings")]
        public async Task<IActionResult> GetReadings()
        {
            var readings = await _dbContext.sensorReadings
                .OrderByDescending(r => r.Timestamp)
                .ToListAsync();

            return Ok(readings);
        }

        // REAL-TIME PROCESSING

        [HttpGet("processing/devices")]
        public IActionResult GetProcessedDevices()
        {
            return Ok(_processingService.GetLiveDevices());
        }

        [HttpGet("processing/history")]
        public IActionResult GetProcessedHistory()
        {
            return Ok(_processingService.GetHistory());
        }

        [HttpPost("processing/process-next")]
        public IActionResult ProcessNextTelemetry()
        {
            var packet = _processingService.ProcessNextTelemetry();

            if (packet == null)
            {
                return NoContent();
            }

            return Ok(packet);
        }

        [HttpPost("processing/process-alert")]
        public IActionResult ProcessNextAlert()
        {
            var alert = _processingService.ProcessNextAlert();

            if (alert == null)
            {
                return NoContent();
            }

            _processingService.AddActiveError(
                $"{alert.DeviceId}:{alert.Message}");

            return Ok(alert);
        }

        [HttpPost("processing/commands")]
        public IActionResult RecordManualCommand(
            [FromBody] ManualCommandDto command)
        {
            if (command == null ||
                string.IsNullOrWhiteSpace(command.DeviceId) ||
                string.IsNullOrWhiteSpace(command.Command))
            {
                return BadRequest("DeviceId and Command are required.");
            }

            _processingService.RecordManualCommand(command);

            return Ok(new
            {
                message = "Manual command recorded.",
                command
            });
        }

        [HttpPost("processing/undo")]
        public IActionResult UndoLastCommand()
        {
            var command = _processingService.UndoLastCommand();

            if (command == null)
            {
                return BadRequest("There is no command to undo.");
            }

            return Ok(new
            {
                message = "Previous command retrieved. Execute the reverse device action separately.",
                command,
                valueToRestore = command.PreviousValue
            });
        }

        [HttpGet("processing/active-errors")]
        public IActionResult GetActiveErrors()
        {
            return Ok(_processingService.GetActiveErrors());
        }

        [HttpGet("processing/suggestions")]
        public IActionResult GetSuggestedActions()
        {
            return Ok(_processingService.GetSuggestedActions());
        }

        [HttpGet("processing/alerts")]
        public IActionResult GetPendingAlerts()
        {
            return Ok(_processingService.GetPendingAlerts());
        }

        [HttpGet("processing/commands")]
        public IActionResult GetCommandHistory()
        {
            return Ok(_processingService.GetCommandHistory());
        }

        // SENSOR ON/OFF STATUS

        [HttpPut("{id}/status")]
        public async Task<IActionResult> ToggleSensorStatus(
            string id,
            [FromBody] SensorStatusDto status)
        {
            if (status == null)
            {
                return BadRequest("Sensor status is required.");
            }

            var device = await _dbContext.StreamDevices
                .FirstOrDefaultAsync(d => d.Id == id);

            if (device == null)
            {
                return NotFound("Sensor device was not found.");
            }

            device.IsOn = status.IsOn;

            await _dbContext.SaveChangesAsync();

            return Ok(new
            {
                message = $"Sensor turned {(device.IsOn ? "ON" : "OFF")}.",
                device.Id,
                device.StreamDeviceId,
                device.IsOn
            });
        }
    }
}
