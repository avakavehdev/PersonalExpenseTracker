using PET_Data.Interface;
using PET_Data.Models;
using System.Net;
using System.Net.Http.Json;

namespace PET_Data.RestRepository
{
    public class RestExpenseCategoryRepository : IExpenseCategoryRepository
    {
        HttpClient Client = new HttpClient();

        public RestExpenseCategoryRepository()
        {
            Client.BaseAddress = new Uri(Configs.ApiBaseAdress);
        }

        public async Task<ExpenseCategory?> Find(Guid id)
        {
            HttpResponseMessage responseMessage = await Client.GetAsync($"Categories/Find/{id}");

            if (responseMessage.StatusCode != HttpStatusCode.OK)
                return null;

            return await responseMessage.Content.ReadFromJsonAsync<ExpenseCategory>();
        }

        public async Task<List<ExpenseCategory>> Get()
        {
            HttpResponseMessage responseMessage = await Client.GetAsync($"Categories/Get");

            string responseText = await responseMessage.Content.ReadAsStringAsync();

            List<ExpenseCategory>? categories = await responseMessage.Content.ReadFromJsonAsync<List<ExpenseCategory>>();

            // Return an empty list instead of null if the API response contains no category data
            return categories ?? new List<ExpenseCategory>();
        }

        public async Task<(bool, string)> Save(ExpenseCategory category)
        {
            HttpResponseMessage responseMessage = await Client.PostAsJsonAsync("Categories/Save", category);

            string serverMessage = await responseMessage.Content.ReadAsStringAsync();

            if (responseMessage.StatusCode == HttpStatusCode.OK)
            {
                return (true, serverMessage);
            }

            // Return the HTTP status code and server message when the request fails
            return (false,$"Status: {responseMessage.StatusCode}\n{serverMessage}");
        }

        public async Task<(bool, string)> Update(ExpenseCategory category)
        {
            HttpResponseMessage responseMessage = await Client.PostAsJsonAsync("Categories/Save", category);

            string serverMessage = await responseMessage.Content.ReadAsStringAsync();

            if (responseMessage.StatusCode == HttpStatusCode.OK)
            {
                return (true, serverMessage);
            }

            return (false,$"Status:{responseMessage.StatusCode}\n{serverMessage}");
        }
    }
}

// Vaghti mikhaim be API az tarighe WPF darkhast bedim
// (Client Side) Darkhast e HTTP mifreste be Controller 