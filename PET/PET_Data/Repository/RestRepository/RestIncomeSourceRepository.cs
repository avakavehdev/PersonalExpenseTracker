using PET_Data.Interface;
using PET_Data.Models;
using System.Net;
using System.Net.Http.Json;

namespace PET_Data.Repository.RestRepository
{
    public class RestIncomeSourceRepository : IIncomeSourceRepository
    {
        HttpClient _httpClient = new HttpClient();

        public RestIncomeSourceRepository()
        {
              _httpClient.BaseAddress = new Uri(Configs.ApiBaseAdress);
        }

        public async Task<List<IncomeSource>> GetAsync()
        {
            // Send the GET request and keep the full HTTP response
            HttpResponseMessage response = await _httpClient.GetAsync("IncomeSources/Get"); // F11 cannot step directly into a Controller when the API is running separately in IIS.
                                                                                            // Run the API in Debug mode and call its debug URL, for example with Postman.

            // No content means there is no data yet
            if (response.StatusCode == HttpStatusCode.NoContent)
                return new List<IncomeSource>();

            // Throw an error for unsuccessful responses like 404 or 500
            response.EnsureSuccessStatusCode();

            // Convert the JSON response body into a list
            List<IncomeSource>? sources = await response.Content.ReadFromJsonAsync<List<IncomeSource>>();

            // Return an empty list instead of null
            return sources ?? new List<IncomeSource>();
        }

        public async Task<(bool, string)> Save(IncomeSource incomeSource)
        {
            bool isSaved =true;
            HttpResponseMessage response= await _httpClient.PostAsJsonAsync<IncomeSource>("IncomeSources/Save", incomeSource);
            if (response.StatusCode != HttpStatusCode.OK)
            {
                isSaved = false;
            }
            string message =await response.Content.ReadAsStringAsync();
            return (isSaved, message);
        }
    }
}
