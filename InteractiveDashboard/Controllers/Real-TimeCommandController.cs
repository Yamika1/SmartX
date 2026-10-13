using InteractiveDashboard.Models;
using Microsoft.AspNetCore.Mvc;
using System.Text;
using System.Text.Json;

namespace InteractiveDashboard.Controllers
{
    public class Real_TimeCommandController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public Real_TimeCommandController(IHttpClientFactory httpClientFactory)
        {

            _httpClientFactory = httpClientFactory;

        }

        [HttpGet]
        public async Task<IActionResult> Index(string searchstring)
        {
            /*
             var devices = from d in _context.StreamDevices
            select d;
            if(!string.IsNullOrEmpty(searchstring))
            {
            devices = devices.Where(d => d.Name.Contains(searchstring));
                    return View(await _context.StreamDevice.Include(d => d.Name).ToListAsync());
            }
            return View(await _context.StreamDevice.Include(d => d.Name).Include(d => d.Category).ToListAsync());

             */
            var client = _httpClientFactory.CreateClient("Real-TimeCommandApi");

            var response = await client.GetAsync("Real-TimeCommand");

            if (!response.IsSuccessStatusCode)
            {

                return View(new List<StreamDevice>());

            }

            var json = await response.Content.ReadAsStringAsync();

            var devices = JsonSerializer.Deserialize<List<StreamDevice>>(json, new JsonSerializerOptions
            {

                PropertyNameCaseInsensitive = true
            }) ?? new List<StreamDevice>();

            ViewBag.TotalDevices = CountDevices(devices, 0);

            ViewBag.TotalCategories = devices.Where(x => !string.IsNullOrEmpty(x.Category)).Select(x => x.Category).Distinct().Count();

            return View(devices);
        }

        private int CountDevices(List<StreamDevice> devices, int index)
        {
            if (index >= devices.Count)
            {
                return 0;
            }

            return 1 + CountDevices(devices, index + 1);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("Id,StreamDeviceId,Name,Zone")]
        StreamDevice streamDevice)
        {
            if (!ModelState.IsValid)
            {
                return View(streamDevice);
            }

            var client = _httpClientFactory.CreateClient("Real-TimeCommandApi");

            var json = JsonSerializer.Serialize(streamDevice);

            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await client.PostAsync("StreamDevices", content); 
            
            if (!response.IsSuccessStatusCode)
            {

                ModelState.AddModelError("", "Unable to add the device through the API.");

                return View(streamDevice);

            }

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

            var response = await client.GetAsync($"Real-TimeCommands/{id}");
            if (!response.IsSuccessStatusCode)
            {
                return NotFound();
            }

            var json = await response.Content.ReadAsStringAsync();
            var streamDevice = JsonSerializer.Deserialize<SensorPayload>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });
            if (streamDevice == null)
            {
                return NotFound();
            }
          
            return View(streamDevice);
        }

    }

}