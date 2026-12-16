using PET_Blazor.Components;
using PET_Data.Interface;
using PET_Data.Repository.RestRepository;
using PET_Data.RestRepository;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container..
builder.Services.AddRazorComponents().AddInteractiveWebAssemblyComponents();
builder.Services.AddScoped<IIncomeSourceRepository, RestIncomeSourceRepository>();
builder.Services.AddScoped<IExpenseCategoryRepository, RestExpenseCategoryRepository>();
builder.Services.AddScoped<IExpenseRowRepository, RestExpenseRowRepository>();
builder.Services.AddScoped<IExpenseCellRepository, RestExpenseCellRepository>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseWebAssemblyDebugging();
}
else
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveWebAssemblyRenderMode()
    .AddAdditionalAssemblies(typeof(PET_Blazor.Client._Imports).Assembly);

app.Run();
