using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApi_ProgPartone.Data;
using WebApi_ProgPartone.Models;
using WebApi_ProgPartone.Models.Entities;

namespace WebApi_ProgPartone.Controllers
{
    [Route("api/RealTimeCommand")]
    [ApiController]
    public class RealTimeCommandController : ControllerBase
    {
        private readonly ApplicationDbContext _dbContext;

        public RealTimeCommandController(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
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

            var device = new StreamDevice
            {
                Id = Guid.NewGuid().ToString(),
                StreamDeviceId = addStreamDevice.StreamDeviceId,
                Name = addStreamDevice.Name,
                Zone = addStreamDevice.Zone,
                Category = addStreamDevice.Category,
                Device = addStreamDevice.Device,
                Reading = addStreamDevice.Reading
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
     .FirstOrDefaultAsync(d => d.Device == addSensorReading.Device);

            if (device == null)
            {
                return NotFound($"Device '{addSensorReading.Device}' was not found.");
            }


            device.Reading = addSensorReading.Reading;


            _dbContext.sensorReadings.Add(new SensorReading
            {
                Device = device.Device,
                Reading = addSensorReading.Reading,
                Timestamp = DateTime.UtcNow
            });

            await _dbContext.SaveChangesAsync();

            return Ok(device);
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
    }
}
