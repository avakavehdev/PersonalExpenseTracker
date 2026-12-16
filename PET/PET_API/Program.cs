using Microsoft.EntityFrameworkCore;
using PET_API.EFRepository;
using PET_Data;
using PET_Data.Interface;
using PET_Data.Repository.EFRepository;
using PET_Data.RestRepository;
using System.Text.Json.Serialization;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers()

    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
    });
builder.Services.AddCors(options =>
{
    options.AddPolicy("BlazorClient", policy =>
    {
        policy.WithOrigins("https://localhost:7157")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});
builder.Services.AddControllers();

builder.Services.AddDbContext<PET_DbContext>(options=> options.UseSqlServer(Configs.ConnectionString)); //Agar dar Controller ha, constructori be dbContext niaz dasht, khodet otomat behesh tazrigh kon

builder.Services.AddScoped<IExpenseRowRepository, EFExpenseRowRepository>(); //Agar dar constructori be IExpenseRepository niaz dashti, ye obj az EFExpenseRepository besaz va behesh tazrigh kon
builder.Services.AddScoped<IMonthDescriptionRepository, EFMonthDescriptionRepository>(); 
builder.Services.AddScoped<IIncomeSourceRepository, EFIncomeSourceRepository>(); 
builder.Services.AddScoped<IIncomeEntryRepository, EFIncomeEntryRepository>();
builder.Services.AddScoped<IExpenseCategoryRepository, EFExpenseCategoryRepository>();
builder.Services.AddScoped<IExpenseRowRepository, EFExpenseRowRepository>();
builder.Services.AddScoped<IExpenseCellRepository, EFExpenseCellRepository>();

WebApplication? app = builder.Build();
app.UseCors("BlazorClient");   // before UseAuthorization and MapControllers
app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
