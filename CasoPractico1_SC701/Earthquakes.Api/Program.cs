using Earthquakes.Api.Services;
using Earthquakes.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddMemoryCache();

string? connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<EarthquakeDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddScoped<IEarthquakeRepository, EarthquakeRepository>();
builder.Services.AddHttpClient<IUsgsEarthquakeService, UsgsEarthquakeService>();
builder.Services.AddHttpClient<IRestCountriesService, RestCountriesService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    IUsgsEarthquakeService usgsService = scope.ServiceProvider.GetRequiredService<IUsgsEarthquakeService>();
    await usgsService.InitializeDatabaseIfEmptyAsync();
}

app.Run();