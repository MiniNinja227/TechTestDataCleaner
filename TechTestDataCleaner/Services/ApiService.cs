// Adding tools needed for web requests and JSON handling
using System.Net.Http.Headers;
using System.Text.Json;
using TechTestDataCleaner.Models;

namespace TechTestDataCleaner.Services

{
    public class ApiService
    {
        //Make internal API
        private readonly HttpClient _httpClient; //Reusable HTTP client that is readonly to be not be recreated repeatedly

        public ApiService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        // Call external API using API Key and return data as C# Object
        public async Task<List<RawLearner>> GetRawLearners()
        {
            _httpClient.DefaultRequestHeaders.Clear(); //Remove previous headers incase reused

            // Setting API key with one provided
            _httpClient.DefaultRequestHeaders.Add("x-api-key", "Xpt3r1sAppr3nt1c3K3y"); //Here is key setup incase wanting to change

            // API call and await response
            var response = await _httpClient.GetAsync("https://baltictask-djesf9dudahvaca9.ukwest-01.azurewebsites.net/api/learnerdata"); 

            // Makes sure the calls are a success and throws if 401/403/500
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();

            //Convert JSON to C# object
            var result = JsonSerializer.Deserialize<ApiResponse>(json);

            //Return Data accounting for nulls while returning a list
            return result?.data ?? new List<RawLearner>();
        }
    }
}
