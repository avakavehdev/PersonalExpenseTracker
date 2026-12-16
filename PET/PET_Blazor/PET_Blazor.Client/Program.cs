using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using PET_Data.Interface;
using PET_Data.Repository.RestRepository;
using PET_Data.RestRepository;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.Services.AddScoped<IIncomeSourceRepository, RestIncomeSourceRepository>();
builder.Services.AddScoped<IExpenseCategoryRepository, RestExpenseCategoryRepository>();
builder.Services.AddScoped<IExpenseRowRepository, RestExpenseRowRepository>();
builder.Services.AddScoped<IExpenseCellRepository, RestExpenseCellRepository>();
await builder.Build().RunAsync();
