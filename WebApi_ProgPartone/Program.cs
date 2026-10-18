
using Microsoft.EntityFrameworkCore;
using WebApi_ProgPartone.Data;
using WebApi_ProgPartone.Services;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("WebApi_ProgPartoneContext")
    ?? throw new InvalidOperationException(
        "Connection string 'WebApi_ProgPartoneContext' not found.");

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddSingleton<RealTimeProcessingService>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("MvcDashboard", policy =>
    {
        policy
            .AllowAnyOrigin()
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("MvcDashboard");

app.UseAuthorization();

app.MapControllers();

app.Run();
