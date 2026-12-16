using PET_Data.Interface;
using PET_Data.Models;
using System.Net;
using System.Net.Http.Json;

namespace PET_Data.Repository.RestRepository
{
    public class RestIncomeEntryRepository : IIncomeEntryRepository
    {
        HttpClient _httpClient = new HttpClient();

        public RestIncomeEntryRepository()
        {
              _httpClient.BaseAddress = new Uri(Configs.ApiBaseAdress);
        }

        public async Task<List<IncomeEntry>> GetAsync(int year, int month)
        {
            HttpResponseMessage response = await _httpClient.GetAsync($"IncomeEntries/Get/{year}/{month}"); 
                                                                                            

            if (response.StatusCode == HttpStatusCode.NoContent)
                return new List<IncomeEntry>();

            response.EnsureSuccessStatusCode();

            List<IncomeEntry>? incomeEntries = await response.Content.ReadFromJsonAsync<List<IncomeEntry>>();

            return incomeEntries ?? new List<IncomeEntry>();
        }

        public async Task<List<IncomeEntry>> GetAsync()
        {
            // Send the GET request and keep the full HTTP response
            HttpResponseMessage response = await _httpClient.GetAsync("IncomeEntries/Get"); // F11 cannot step directly into a Controller when the API is running separately in IIS.
                                                                                            // Run the API in Debug mode and call its debug URL, for example with Postman.

            // No content means there is no data yet
            if (response.StatusCode == HttpStatusCode.NoContent)
                return new List<IncomeEntry>();

            // Throw an error for unsuccessful responses like 404 or 500
            response.EnsureSuccessStatusCode();

            // Convert the JSON response body into a list
            List<IncomeEntry>? incomeEntries = await response.Content.ReadFromJsonAsync<List<IncomeEntry>>();

            // Return an empty list instead of null
            return incomeEntries ?? new List<IncomeEntry>();
        }

        public async Task<(bool, string)> SaveAsync(IncomeEntry IncomeEntry)  // todo: dore:=> From Body
        {
            bool isSaved =true;
            IncomeEntry.IncomeSource = null;
            HttpResponseMessage response= await _httpClient.PostAsJsonAsync<IncomeEntry>("IncomeEntries/Save", IncomeEntry);
            if (response.StatusCode != HttpStatusCode.OK)
            {
                isSaved = false;
            }
            string message =await response.Content.ReadAsStringAsync();
            return (isSaved, message);
        }

        public async Task<(bool, string)> DeleteAsync(Guid id)
        {
            bool isDeleted = true;
            HttpResponseMessage response = await _httpClient.DeleteAsync($"IncomeEntries/Delete/{id}");  // todo:=> dore: From Route

            if (response.StatusCode != HttpStatusCode.OK)
            {
                isDeleted = false;
            }
            string message = await response.Content.ReadAsStringAsync();
            return (isDeleted, message);
        }
    }
}
