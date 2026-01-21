using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using V2S.Acars.Core.Models;

namespace V2S.Acars.Core
{
    public class V2SAPIClient
    {
        private readonly HttpClient _client;
        private readonly string _baseUrl;

        public V2SAPIClient(string baseUrl = "https://v2svirtualalliance.web.app")
        {
            _baseUrl = baseUrl;
            _client = new HttpClient();
        }

        public async Task<(bool Success, string Message)> LoginAsync(string username, string password)
        {
            try
            {
                var payload = new { username, password };
                var json = JsonConvert.SerializeObject(payload);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _client.PostAsync($"{_baseUrl}/api/auth/login", content);
                var responseBody = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    return (true, "Login successful");
                }

                dynamic errorData = JsonConvert.DeserializeObject(responseBody);
                return (false, errorData?.error?.ToString() ?? "Login failed");
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }

        public async Task<object?> GetBookingAsync(string username)
        {
            try
            {
                // Cache Buster: Client-side timestamp
                long t = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
                var response = await _client.GetAsync($"{_baseUrl}/api/bookings?username={username}&t={t}");
                
                if (response.IsSuccessStatusCode)
                {
                    var body = await response.Content.ReadAsStringAsync();
                    dynamic data = JsonConvert.DeserializeObject(body);
                    return data.booking;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching booking: {ex.Message}");
            }
            return null;
        }

        public async Task<(bool Success, string Message)> SubmitPirepAsync(object pirepData)
        {
            try
            {
                var json = JsonConvert.SerializeObject(pirepData);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _client.PostAsync($"{_baseUrl}/api/pireps", content);
                var body = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    dynamic res = JsonConvert.DeserializeObject(body);
                    return (true, res?.message?.ToString() ?? "PIREP Submitted");
                }

                return (false, "Submission failed");
            }
            catch (Exception ex)
            {
                return (false, ex.Message);
            }
        }
    }
}
