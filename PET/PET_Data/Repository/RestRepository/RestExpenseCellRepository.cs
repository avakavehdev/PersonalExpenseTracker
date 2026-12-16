using PET_Data.Interface;
using PET_Data.Models;
using System.Net;
using System.Net.Http.Json;

namespace PET_Data.RestRepository
{
    public class RestExpenseCellRepository : IExpenseCellRepository
    {
        HttpClient Client = new HttpClient();

        public RestExpenseCellRepository()
        {
            Client.BaseAddress = new Uri(Configs.ApiBaseAdress);
        }

        public async Task<ExpenseCell?> Find(Guid id)
        {
            HttpResponseMessage responseMessage = await Client.GetAsync($"ExpenseCells/Find/{id}");

            if (responseMessage.StatusCode != HttpStatusCode.OK)
                return null;

            return await responseMessage.Content.ReadFromJsonAsync<ExpenseCell>();
        }

        public async Task<List<ExpenseCell>> Get(DateTime date)
        {
            HttpResponseMessage responseMessage = await Client.GetAsync($"ExpenseCells/Get/{date.ToString("yyyy-MM-dd")}");

            string responseText = await responseMessage.Content.ReadAsStringAsync();

            List<ExpenseCell>? cells = await responseMessage.Content.ReadFromJsonAsync<List<ExpenseCell>>();

            // Return an empty list instead of null if the API response contains no cell data
            return cells ?? new List<ExpenseCell>();
        }

        public async Task<(bool, string)> Save(ExpenseCell cell)
        {
            HttpResponseMessage responseMessage = await Client.PostAsJsonAsync("ExpenseCells/Save", cell);

            string serverMessage = await responseMessage.Content.ReadAsStringAsync();

            if (responseMessage.StatusCode == HttpStatusCode.OK)
            {
                return (true, serverMessage);
            }

            // Return the HTTP status code and server message when the request fails
            return (false,$"Status: {responseMessage.StatusCode}\n{serverMessage}");
        }

        public async Task<(bool, string)> Update(ExpenseCell cell)
        {
            HttpResponseMessage responseMessage = await Client.PostAsJsonAsync("ExpenseCells/Save", cell);

            string serverMessage = await responseMessage.Content.ReadAsStringAsync();

            if (responseMessage.StatusCode == HttpStatusCode.OK)
            {
                return (true, serverMessage);
            }

            return (false,$"Status:{responseMessage.StatusCode}\n{serverMessage}");
        }
    }
}
//ToDo: Use Generic for repositories

// Vaghti mikhaim be API az tarighe WPF darkhast bedim
// (Client Side) Darkhast e HTTP mifreste be Controller 