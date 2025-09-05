using Microsoft.EntityFrameworkCore;
using WeatherNotificationApi.Models;
using WeatherNotificationApi.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddDbContext<WeatherNotifierDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Scoped olarak kalacak servisler
builder.Services.AddScoped<NotificationService>();
builder.Services.AddScoped<NotificationProcessingService>();
builder.Services.AddScoped<UserService>();
builder.Services.AddHttpClient<WeatherApiClient>();
builder.Services.AddHttpClient<SendMailApiClient>();

// HostedService olarak ekle
builder.Services.AddHostedService<NotificationScheduler>();

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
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
