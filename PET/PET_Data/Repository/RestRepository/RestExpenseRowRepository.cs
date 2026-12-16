using PET_Data.Interface;
using PET_Data.Models;
using System.Net;
using System.Net.Http.Json;

namespace PET_Data.RestRepository
{
    public class RestExpenseRowRepository : IExpenseRowRepository
    {
        HttpClient Client = new HttpClient();

        public RestExpenseRowRepository()
        {
            Client.BaseAddress = new Uri(Configs.ApiBaseAdress);
        }

        public async Task<ExpenseRow?> Find(Guid id)
        {
            HttpResponseMessage responseMessage = await Client.GetAsync($"ExpenseRows/Find/{id}");

            if (responseMessage.StatusCode != HttpStatusCode.OK)
                return null;

            return await responseMessage.Content.ReadFromJsonAsync<ExpenseRow>();
        }

        public async Task<List<ExpenseRow>> Get(DateTime date)
        {
            HttpResponseMessage responseMessage = await Client.GetAsync($"ExpenseRows/Get/{date.ToString("yyyy-MM-dd")}");

            string responseText = await responseMessage.Content.ReadAsStringAsync();

            List<ExpenseRow>? expenses = await responseMessage.Content.ReadFromJsonAsync<List<ExpenseRow>>();

            // Return an empty list instead of null if the API response contains no expense data
            return expenses ?? new List<ExpenseRow>();
        }

        public async Task<(bool, string)> Save(ExpenseRow expense)
        {
            HttpResponseMessage responseMessage = await Client.PostAsJsonAsync("ExpenseRows/Save", expense);

            string serverMessage = await responseMessage.Content.ReadAsStringAsync();

            if (responseMessage.StatusCode == HttpStatusCode.OK)
            {
                return (true, serverMessage);
            }

            // Return the HTTP status code and server message when the request fails
            return (false,$"Status: {responseMessage.StatusCode}\n{serverMessage}");
        }

        public async Task<(bool, string)> Update(ExpenseRow expense)
        {
            HttpResponseMessage responseMessage = await Client.PostAsJsonAsync("ExpenseRows/Save", expense);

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