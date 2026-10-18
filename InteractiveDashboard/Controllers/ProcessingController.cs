
using InteractiveDashboard.Models;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;
using System.Text.Json;

namespace InteractiveDashboard.Controllers
{
    public class ProcessingController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        private readonly JsonSerializerOptions _jsonOptions = new()
        {
            PropertyNameCaseInsensitive = true,
            WriteIndented = true
        };

        public ProcessingController(
            IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        private async Task<string> GetJsonAsync(
            HttpClient client,
            string endpoint)
        {
            try
            {
                var response = await client.GetAsync(endpoint);

                if (!response.IsSuccessStatusCode)
                {
                    return JsonSerializer.Serialize(new
                    {
                        error = $"API returned {(int)response.StatusCode}"
                    }, _jsonOptions);
                }

                var json = await response.Content.ReadAsStringAsync();

                if (string.IsNullOrWhiteSpace(json))
                    return "[]";

                using var document = JsonDocument.Parse(json);

                return JsonSerializer.Serialize(
                    document.RootElement, _jsonOptions);
            }
            catch (HttpRequestException)
            {
                return """{"error":"Could not connect to the API."}""";
            }
            catch (JsonException)
            {
                return """{"error":"The API returned invalid JSON."}""";
            }
        }

        private async Task<IActionResult> LoadDashboardAsync(
            string? message = null,
            string? errorMessage = null)
        {
            var client = _httpClientFactory.CreateClient("Api");

            var model = new ProcessingDashboardViewModel
            {
                Message = message,
                ErrorMessage = errorMessage,

                LiveDevicesJson = await GetJsonAsync(
                    client,
                    "api/RealTimeCommand/processing/devices"),

                HistoryJson = await GetJsonAsync(
                    client,
                    "api/RealTimeCommand/processing/history"),

                PriorityAlertsJson = await GetJsonAsync(
                    client,
                    "api/RealTimeCommand/processing/alerts"),

                CommandHistoryJson = await GetJsonAsync(
                    client,
                    "api/RealTimeCommand/processing/commands"),

                ActiveErrorsJson = await GetJsonAsync(
                    client,
                    "api/RealTimeCommand/processing/active-errors"),

                SuggestedActionsJson = await GetJsonAsync(
                    client,
                    "api/RealTimeCommand/processing/suggestions")
            };

            return View("Index", model);
        }

        [HttpGet]
        public Task<IActionResult> Index()
        {
            return LoadDashboardAsync();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ProcessNext()
        {
            var client = _httpClientFactory.CreateClient("Api");

            var response = await client.PostAsync(
                "api/RealTimeCommand/processing/process-next", null);

            if (response.StatusCode ==
                System.Net.HttpStatusCode.NoContent)
            {
                return await LoadDashboardAsync(
                    errorMessage: "There is no telemetry waiting to be processed.");
            }

            if (!response.IsSuccessStatusCode)
            {
                return await LoadDashboardAsync(
                    errorMessage: "Could not process telemetry.");
            }

            return await LoadDashboardAsync(
                message: "Telemetry processed successfully.");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ProcessAlert()
        {
            var client = _httpClientFactory.CreateClient("Api");

            var response = await client.PostAsync(
                "api/RealTimeCommand/processing/process-alert", null);

            if (response.StatusCode ==
                System.Net.HttpStatusCode.NoContent)
            {
                return await LoadDashboardAsync(
                    errorMessage: "There are no pending priority alerts.");
            }

            if (!response.IsSuccessStatusCode)
            {
                return await LoadDashboardAsync(
                    errorMessage: "Could not process the priority alert.");
            }

            return await LoadDashboardAsync(
                message: "Priority alert processed successfully.");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RecordCommand(
            ProcessingDashboardViewModel model)
        {
            if (string.IsNullOrWhiteSpace(model.DeviceId) ||
                string.IsNullOrWhiteSpace(model.Command))
            {
                return await LoadDashboardAsync(
                    errorMessage: "Device ID and command are required.");
            }

            var client = _httpClientFactory.CreateClient("Api");

            var response = await client.PostAsJsonAsync(
                "api/RealTimeCommand/processing/commands",
                new
                {
                    model.DeviceId,
                    model.Command,
                    model.PreviousValue,
                    model.NewValue,
                    Timestamp = DateTime.UtcNow
                });

            if (!response.IsSuccessStatusCode)
            {
                var details = await response.Content.ReadAsStringAsync();

                return await LoadDashboardAsync(
                    errorMessage: $"Could not record command: {details}");
            }

            return await LoadDashboardAsync(
                message: "Manual command recorded.");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Undo()
        {
            var client = _httpClientFactory.CreateClient("Api");

            var response = await client.PostAsync(
                "api/RealTimeCommand/processing/undo", null);

            if (!response.IsSuccessStatusCode)
            {
                var details = await response.Content.ReadAsStringAsync();

                return await LoadDashboardAsync(
                    errorMessage: $"Undo failed: {details}");
            }

            return await LoadDashboardAsync(
                message: "The last command was removed from command history. " +
                         "The device itself has not been reversed.");
        }
    }
}
