using Microsoft.EntityFrameworkCore;
using ZeypersoApi.Data;
using ZeypersoApi.Repositories;
using ZeypersoApi.Services;
var builder = WebApplication.CreateBuilder(args);




builder.Services.AddControllers();
 https://aka.ms/aspnetcore/swashbuckle

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer("Server=LAPTOP-JB3N7P5R\\SQLEXPRESS;" +
    "Database=PersonelLDB;Trusted_Connection=True;TrustServerCertificate=True"));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


builder.Services.AddScoped<IPersonelRepository, PersonelRepository>();
builder.Services.AddScoped<IPersonelService, PersonelService>();

var app = builder.Build();


if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();
app.MapControllers();

app.Run();
