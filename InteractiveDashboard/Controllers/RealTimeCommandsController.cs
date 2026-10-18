using InteractiveDashboard.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;

namespace InteractiveDashboard.Controllers
{
    public class RealTimeCommandsController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        private readonly JsonSerializerOptions _jsonOptions =
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

        public RealTimeCommandsController(
            IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string? searchstring)
        {
            var client = _httpClientFactory.CreateClient("Api");

            var deviceResponse = await client.GetAsync(
                "api/RealTimeCommand");

            var readingResponse = await client.GetAsync(
                "api/RealTimeCommand/readings");

            var devices = new List<StreamDevice>();
            var readings = new List<SensorReading>();

            if (deviceResponse.IsSuccessStatusCode)
            {
                devices = await deviceResponse.Content
                    .ReadFromJsonAsync<List<StreamDevice>>(_jsonOptions)
                    ?? new List<StreamDevice>();
            }
            else
            {
                TempData["ErrorMessage"] =
                    $"Could not load devices. API returned " +
                    $"{(int)deviceResponse.StatusCode} " +
                    $"{deviceResponse.ReasonPhrase}.";
            }

            if (readingResponse.IsSuccessStatusCode)
            {
                readings = await readingResponse.Content
                    .ReadFromJsonAsync<List<SensorReading>>(_jsonOptions)
                    ?? new List<SensorReading>();
            }

            if (!string.IsNullOrWhiteSpace(searchstring))
            {
                devices = devices
                    .Where(d =>
                        !string.IsNullOrWhiteSpace(d.Name) &&
                        d.Name.Contains(
                            searchstring,
                            StringComparison.OrdinalIgnoreCase))
                    .ToList();

                readings = readings
                    .Where(r =>
                        !string.IsNullOrWhiteSpace(r.Device) &&
                        r.Device.Contains(
                            searchstring,
                            StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            ViewBag.TotalSensors = devices.Count;

            ViewBag.TotalCategories = devices
                .Where(d => !string.IsNullOrWhiteSpace(d.Category))
                .Select(d => d.Category)
                .Distinct()
                .Count();

            ViewBag.SearchString = searchstring;

            var viewModel = new RealTimeCommandsViewModel
            {
                Devices = devices,
                Readings = readings
            };

            return View(viewModel);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(StreamDevice model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var client = _httpClientFactory.CreateClient("Api");

            var response = await client.PostAsJsonAsync("api/RealTimeCommand", model);

            if (response.IsSuccessStatusCode)
            {
                TempData["SuccessMessage"] = "Sensor device added successfully.";
                return RedirectToAction(nameof(Index));
            }

            var error = await response.Content.ReadAsStringAsync();

            ModelState.AddModelError(
                string.Empty,
                $"The API could not save the sensor device. " +
                $"Status: {(int)response.StatusCode}. Details: {error}");

            return View(model);
        }

        private async Task LoadDeviceOptionsAsync()
        {
            var client = _httpClientFactory.CreateClient("Api");
            var response = await client.GetAsync("api/RealTimeCommand");

            var devices = response.IsSuccessStatusCode
                ? await response.Content
                    .ReadFromJsonAsync<List<StreamDevice>>(_jsonOptions)
                    ?? new List<StreamDevice>()
                : new List<StreamDevice>();

            ViewBag.DeviceOptions = devices
                .Where(d => !string.IsNullOrWhiteSpace(d.Device))
                .Select(d => new SelectListItem
                {
                    Value = d.Device,
                    Text = $"{d.Name} ({d.Device})"
                })
                .ToList();
        }

        [HttpGet]
        public async Task<IActionResult> CreateData()
        {
            await LoadDeviceOptionsAsync();
            return View(new SensorReading());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateData(
            [Bind("Device,Reading")] SensorReading model)
        {
            if (!ModelState.IsValid)
            {
                await LoadDeviceOptionsAsync();
                return View(model);
            }

            var client = _httpClientFactory.CreateClient("Api");

            var response = await client.PostAsJsonAsync(
                "api/RealTimeCommand/device-data",
                new { model.Device, model.Reading });

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                ModelState.AddModelError(string.Empty, $"Saving reading failed: {error}");
                await LoadDeviceOptionsAsync();
                return View(model);
            }

            TempData["SuccessMessage"] = "Reading saved successfully!";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Details(string? id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return NotFound();
            }

            var client = _httpClientFactory.CreateClient("Api");

            var response = await client.GetAsync(
                $"api/RealTimeCommand/{Uri.EscapeDataString(id)}");

            if (!response.IsSuccessStatusCode)
            {
                return NotFound();
            }

            var device = await response.Content
                .ReadFromJsonAsync<StreamDevice>(_jsonOptions);

            if (device == null)
            {
                return NotFound();
            }

            return View(device);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ImportPart1Registrations()
        {
            var client = _httpClientFactory.CreateClient("Api");


            var sourceResponse = await client.GetAsync(
                "api/SensorPayloads");

            if (!sourceResponse.IsSuccessStatusCode)
            {
                var error = await sourceResponse.Content
                    .ReadAsStringAsync();

                TempData["ImportMessage"] =
                    $"Could not retrieve Part 1 sensors. API returned " +
                    $"{(int)sourceResponse.StatusCode} " +
                    $"{sourceResponse.ReasonPhrase}. {error}";

                return RedirectToAction(nameof(Index));
            }

            var sourceDevices = await sourceResponse.Content
                .ReadFromJsonAsync<List<SensorRegistration>>(_jsonOptions)
                ?? new List<SensorRegistration>();


            var existingResponse = await client.GetAsync(
                "api/RealTimeCommand");

            if (!existingResponse.IsSuccessStatusCode)
            {
                var error = await existingResponse.Content
                    .ReadAsStringAsync();

                TempData["ImportMessage"] =
                    $"Could not retrieve existing devices. API returned " +
                    $"{(int)existingResponse.StatusCode} " +
                    $"{existingResponse.ReasonPhrase}. {error}";

                return RedirectToAction(nameof(Index));
            }

            var existingDevices = await existingResponse.Content
                .ReadFromJsonAsync<List<StreamDevice>>(_jsonOptions)
                ?? new List<StreamDevice>();

            var existingIds = new HashSet<string>(
                existingDevices
                    .Select(d => d.StreamDeviceId)
                    .Where(id => !string.IsNullOrWhiteSpace(id)),
                StringComparer.OrdinalIgnoreCase);

            var imported = 0;
            var skipped = 0;
            var failed = 0;


            foreach (var sensor in sourceDevices)
            {
                var deviceId = sensor.DeviceID.ToString();

                if (existingIds.Contains(deviceId))
                {
                    skipped++;
                    continue;
                }

                var device = new
                {
                    StreamDeviceId = deviceId,
                    Name = $"Sensor {deviceId}",
                    Zone = sensor.Deployment_Location ?? "Unknown",
                    Category = sensor.Category ?? "Unknown",
                    Device = sensor.MAC_Address ?? "Unknown",
                    Reading = (int)Math.Round(sensor.SensorValue)
                };


                var importResponse = await client.PostAsJsonAsync(
                    "api/RealTimeCommand",
                    device);

                if (importResponse.IsSuccessStatusCode)
                {
                    imported++;
                    existingIds.Add(deviceId);
                }
                else
                {
                    failed++;
                }
            }

            TempData["ImportMessage"] =
                $"Import finished. Imported: {imported}; " +
                $"skipped: {skipped}; failed: {failed}.";

            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleSensor(
            string id,
            bool isOn)
        {
            bool isAjax =
                Request.Headers["X-Requested-With"] == "XMLHttpRequest";

            if (string.IsNullOrWhiteSpace(id))
            {
                if (isAjax)
                {
                    return BadRequest(new { success = false, message = "Invalid sensor ID." });
                }

                TempData["ErrorMessage"] = "Invalid sensor ID.";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                var client = _httpClientFactory.CreateClient("Api");

                var response = await client.PutAsJsonAsync(
                    $"api/RealTimeCommand/{Uri.EscapeDataString(id)}/status",
                    new SensorStatusDto { IsOn = isOn });

                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    var message =
                        $"Could not update sensor status. " +
                        $"API returned {(int)response.StatusCode}: {error}";

                    if (isAjax)
                    {
                        return StatusCode(502, new { success = false, message });
                    }

                    TempData["ErrorMessage"] = message;
                    return RedirectToAction(nameof(Index));
                }

                var successMessage = isOn
                    ? "Sensor turned ON successfully."
                    : "Sensor turned OFF successfully.";

                if (isAjax)
                {
                    return Json(new { success = true, isOn, message = successMessage });
                }

                TempData["SuccessMessage"] = successMessage;
            }
            catch (HttpRequestException)
            {
                var message =
                    "Could not connect to the API. Check that it is running.";

                if (isAjax)
                {
                    return StatusCode(503, new { success = false, message });
                }

                TempData["ErrorMessage"] = message;
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
