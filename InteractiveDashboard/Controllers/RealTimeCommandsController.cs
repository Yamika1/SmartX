using InteractiveDashboard.Models;
using Microsoft.AspNetCore.Mvc;
using System.Text;
using System.Text.Json;

namespace InteractiveDashboard.Controllers
{
    public class RealTimeCommandsController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public RealTimeCommandsController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string searchstring)
        {
            var client = _httpClientFactory.CreateClient("Real-TimeCommandApi");

            var response = await client.GetAsync("api/Real_TimeCommand");

            if (!response.IsSuccessStatusCode)
            {
                ViewBag.TotalDevices = 0;
                ViewBag.TotalCategories = 0;
                ViewBag.SearchString = searchstring;

                return View(new List<StreamDevice>());
            }

            var json = await response.Content.ReadAsStringAsync();

            var devices = JsonSerializer.Deserialize<List<StreamDevice>>(
                json,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                }) ?? new List<StreamDevice>();

            if (!string.IsNullOrWhiteSpace(searchstring))
            {
                devices = devices
                    .Where(d => !string.IsNullOrEmpty(d.Name) &&
                                d.Name.Contains(
                                    searchstring,
                                    StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            ViewBag.TotalDevices = devices.Count;

            ViewBag.TotalCategories = devices
                .Where(d => !string.IsNullOrEmpty(d.Category))
                .Select(d => d.Category)
                .Distinct()
                .Count();

            ViewBag.SearchString = searchstring;

            return View(devices);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("StreamDeviceId,Name,Zone,Category,Device,Reading")]
    StreamDevice streamDevice)
        {
            if (!ModelState.IsValid)
            {
                return View(streamDevice);
            }

            var client = _httpClientFactory.CreateClient("Real-TimeCommandApi");

            var json = JsonSerializer.Serialize(new
            {
                streamDevice.StreamDeviceId,
                streamDevice.Name,
                streamDevice.Zone,
                streamDevice.Category,
                streamDevice.Device,
                streamDevice.Reading
            });

            using var content = new StringContent(
                json,
                Encoding.UTF8,
                "application/json");

            var response = await client.PostAsync(
                "api/Real_TimeCommand",
                content);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();

                ModelState.AddModelError(
                    string.Empty,
                    $"Registration failed: {error}");

                return View(streamDevice);
            }

            TempData["SuccessMessage"] = "Device registered successfully!";

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult CreateData()
        {
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateData(
            [Bind("Device,Reading")]
    SensorReading Reading)
        {
            if (!ModelState.IsValid)
            {
                return View(Reading);
            }

            var client = _httpClientFactory.CreateClient("Real-TimeCommandApi");

            var json = JsonSerializer.Serialize(new
            {

                Reading.Device,
                Reading.Reading
            });

            using var content = new StringContent(
                json,
                Encoding.UTF8,
                "application/json");

            var response = await client.PostAsync(
                "api/Real_TimeCommand",
                content);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();

                ModelState.AddModelError(
                    string.Empty,
                    $"Registration failed: {error}");

                return View(Reading);
            }

            TempData["SuccessMessage"] = "Data registered successfully!";

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var client = _httpClientFactory.CreateClient("Real-TimeCommandApi");

            var response = await client.GetAsync(
                $"api/Real_TimeCommand/{id}");

            if (!response.IsSuccessStatusCode)
            {
                return NotFound();
            }

            var json = await response.Content.ReadAsStringAsync();

            var streamDevice = JsonSerializer.Deserialize<StreamDevice>(
                json,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

            if (streamDevice == null)
            {
                return NotFound();
            }

            return View(streamDevice);
        }

        [HttpGet("data-details")]
        public async Task<IActionResult> DataDetails(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var client = _httpClientFactory.CreateClient("Real-TimeCommandApi");

            var response = await client.GetAsync(
                $"api/Real_TimeCommand/{id}");

            if (!response.IsSuccessStatusCode)
            {
                return NotFound();
            }

            var json = await response.Content.ReadAsStringAsync();

            var deviceDetails = JsonSerializer.Deserialize<SensorReading>(
                json,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

            if (deviceDetails == null)
            {
                return NotFound();
            }

            return View(deviceDetails);
        }
    }
}
