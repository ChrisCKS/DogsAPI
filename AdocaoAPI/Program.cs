using AdocaoAPI.Databse;
using AdocaoAPI.Repository;
using DogsAPI.AdocaoAPI.Service;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddHttpClient<AdocaoService>(client =>
    client.BaseAddress = new Uri("https://dogapi.dog/api/v2/")); 

builder.Services.AddSingleton<DatabaseConnection>();
builder.Services.AddScoped<AdocaoRepository>();


var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();