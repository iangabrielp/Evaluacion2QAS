using System.Net.Http;
using System.Text.Json;
using F1DriversApp.Models;

namespace F1DriversApp.Services
{
    public class F1Service
    {
        private readonly HttpClient _http;
        private const string BaseUrl = "https://f1api.dev/api/drivers";

        public F1Service(HttpClient http)
        {
            _http = http;
        }

        
        public async Task<List<DriverViewModel>> GetDriversAsync(int offset = 0, int limit = 10)
        {
            var url = $"{BaseUrl}?limit={limit}&offset={offset}";
            var resp = await _http.GetStringAsync(url);
            var json = JsonDocument.Parse(resp);

            var list = new List<DriverViewModel>();
            foreach (var item in json.RootElement.GetProperty("drivers").EnumerateArray())
            {
                list.Add(new DriverViewModel
                {
                    DriverId = item.GetProperty("driverId").GetString() ?? "",
                    Name = item.GetProperty("name").GetString() ?? "",
                    Surname = item.GetProperty("surname").GetString() ?? "",
                    Nationality = item.GetProperty("nationality").GetString() ?? ""
                });
            }

            return list;
        }

       
        public async Task<DriverDetailViewModel?> GetDriverDetailAsync(string driverId)
        {
            if (string.IsNullOrWhiteSpace(driverId)) return null;

            var resp = await _http.GetStringAsync($"{BaseUrl}?limit=30&offset=0");
            var json = JsonDocument.Parse(resp);

            var driver = json.RootElement
                             .GetProperty("drivers")
                             .EnumerateArray()
                             .FirstOrDefault(d =>
                                 d.GetProperty("driverId").GetString()?.Equals(driverId, StringComparison.OrdinalIgnoreCase) == true);

            if (driver.ValueKind == JsonValueKind.Undefined) return null;

            return new DriverDetailViewModel
            {
                DriverId = driver.GetProperty("driverId").GetString() ?? "",
                Name = driver.GetProperty("name").GetString() ?? "",
                Surname = driver.GetProperty("surname").GetString() ?? "",
                Nationality = driver.GetProperty("nationality").GetString() ?? "",
                Birthday = driver.GetProperty("birthday").GetString() ?? "",
                UrlWiki = driver.GetProperty("url").GetString() ?? "",
                Number = driver.TryGetProperty("number", out var n) ? n.GetString() : null,
                ShortName = driver.TryGetProperty("shortName", out var s) ? s.GetString() : null
            };
        }
    }
}
