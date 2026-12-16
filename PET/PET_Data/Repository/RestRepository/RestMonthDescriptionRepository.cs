using PET_Data.Interface;
using PET_Data.Models.MonthDescription;
using System.Net.Http.Json;

namespace PET_Data.Repository.RestRepository
{
    public class RestMonthDescriptionRepository : IMonthDescriptionRepository
    {
        HttpClient httpClient = new HttpClient();

        public RestMonthDescriptionRepository()
        {
            httpClient.BaseAddress = new Uri(Configs.ApiBaseAdress);
        }

        public async Task<MonthDescription?> Get(DateTime date)
        {
            HttpResponseMessage responseMessage = await httpClient.GetAsync($"MonthDescriptions/Get/{date:yyyy-MM-dd}");

            if (responseMessage.StatusCode == System.Net.HttpStatusCode.NoContent)
                return null;

            responseMessage.EnsureSuccessStatusCode();

            MonthDescription? monthDescription = await responseMessage.Content.ReadFromJsonAsync<MonthDescription>();

            return monthDescription;
        }

        public async Task<bool> SaveUpdate(MonthDescription monthDescription)
        {
           HttpResponseMessage httpResponseMessage = await httpClient.PostAsJsonAsync<MonthDescription>("MonthDescriptions/SaveUpdate", monthDescription); // From Body
            
            if (httpResponseMessage.StatusCode ==System.Net.HttpStatusCode.OK)
                return true;
            else
                return false;
        }
    }
}
