using BuhlerInterview.GeolocationSF.Logging;
using BuhlerInterview.GeolocationSF.Services;

var builder = WebApplication.CreateBuilder(args);

var logFilePath = Path.Combine(AppContext.BaseDirectory, "Logs", "app.log");
builder.Logging.AddProvider(new FileLoggerProvider(logFilePath));

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddSingleton<ICsvDataService, CsvDataService>();
builder.Services.AddSingleton<IGeoDataSfService, GeoDataSfService>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
