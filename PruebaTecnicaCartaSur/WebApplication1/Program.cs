using WebApplication1.Services.Implementations;
using WebApplication1.Services.Interfaces;
using WebApplication1.Repositories.Interfaces;
using WebApplication1.Repositories.Implementations;
using WebApplication1.Models;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Mapping;
using Microsoft.Extensions.DependencyInjection;



var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

//Loggers
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Registo el dbcontext
builder.Services.AddDbContext<MiDbContext>(options =>
options.UseMySql(builder.Configuration.GetConnectionString("DefaultConnection"),
new MySqlServerVersion(new Version(8, 0, 33)))
);

// Registro AutoMapper
builder.Services.AddAutoMapper(cfg =>
{
    cfg.AddProfile<AutoMapperProfile>();
});

// Inyecto repositorios
builder.Services.AddScoped<IVentaRepository, VentaRepository>();
builder.Services.AddScoped<IEmpleadoRepository, EmpleadoRepository>();

// Inyecto servicios
builder.Services.AddScoped<IEmpleadoService, EmpleadoService>();
builder.Services.AddScoped<IVentaService, VentaService>();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseStaticFiles();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
