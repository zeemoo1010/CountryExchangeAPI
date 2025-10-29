using CountryExchangeAPI.BackgroundServices;
using CountryExchangeAPI.Context;
using CountryExchangeAPI.Repositories;
using CountryExchangeAPI.Services;
using CountryExchangeAPI.Services.ExternalServices;
using Microsoft.EntityFrameworkCore;
using System;

var builder = WebApplication.CreateBuilder(args);

// ?? Add services to the container
builder.Services.AddControllers();

// ?? Configure Swagger for API testing
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ?? Get the connection string from appsettings.json
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");


// Register DbContext
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<ICountryRepository, CountryRepository>();
builder.Services.AddScoped<ICountryService, CountryService>();
builder.Services.AddScoped<ICountryRefreshService, CountryRefreshService>();
builder.Services.AddScoped<IExchangeRateService, ExchangeRateService>();
builder.Services.AddHttpClient();
builder.Services.AddHostedService<CountryUpdateBackgroundService>();


// ?? Build the app
var app = builder.Build();

// ?? Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();