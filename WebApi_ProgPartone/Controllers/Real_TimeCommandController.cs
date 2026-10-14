using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Runtime.InteropServices.Marshalling;
using WebApi_ProgPartone.Data;
using WebApi_ProgPartone.Models;
using WebApi_ProgPartone.Models.Entities;

namespace WebApi_ProgPartone.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class Real_TimeCommandController : ControllerBase
    {
        private readonly ApplicationDbContext dbContext;

        public Real_TimeCommandController(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        [HttpGet]
        public IActionResult GetAllDevices()
        {
            return Ok(dbContext.StreamDevices.ToList());
        }

        [HttpGet]
        [Route("{id:int}")]
        public IActionResult GetDeviceById(int id)
        {
            var streamDevice = dbContext.StreamDevices.Find(id);

            if (streamDevice is null)
                return NotFound();

            return Ok(streamDevice);
        }

        [HttpPost]
        public IActionResult AddSensor(AddStreamDeviceDTO addstreamDevice)
        {
            var addDeviceEntity = new StreamDevice()
            {
                StreamDeviceId =  addstreamDevice.StreamDeviceId,
                Name = addstreamDevice.Name,
                Zone = addstreamDevice.Zone,
                Category = addstreamDevice.Category
            };

            dbContext.Add(addDeviceEntity);
            dbContext.SaveChanges();
            return Ok(addDeviceEntity);
        }

        [HttpPut]
        [Route("{id:int}")]
        public IActionResult UpdateDevice(int id, UpdateStreamDeviceDTO updateDeviceDto)
        {
            var streamDevice = dbContext.StreamDevices.Find(id);

            if (streamDevice is null)
                return NotFound();

            streamDevice.StreamDeviceId = updateDeviceDto.StreamDeviceId;
            streamDevice.Name = updateDeviceDto.Name;
            streamDevice.Zone = updateDeviceDto.Zone;
            streamDevice.Category = updateDeviceDto.Category;

            dbContext.SaveChanges();
            return Ok(streamDevice);
        }


        [HttpDelete]
        [Route("{id:int}")]
        public IActionResult DeleteDevice(int id)
        {
            var streamDevice = dbContext.StreamDevices.Find(id);

            if (streamDevice is null)
                return NotFound();

            dbContext.StreamDevices.Remove(streamDevice);
            dbContext.SaveChanges();
            return Ok();
        }
        [HttpPost("reading")]
        public IActionResult SensorReadingAdd(AddSensorReadingDto addSensorReading)
        {
            var readingEntity = new SensorReading
            {
                Device = addSensorReading.Device,
                Reading = addSensorReading.Reading,
                Timestamp = DateTime.UtcNow
            };

            dbContext.sensorReadings.Add(readingEntity);
            dbContext.SaveChanges();

            return Ok(readingEntity);
        }

    }
}