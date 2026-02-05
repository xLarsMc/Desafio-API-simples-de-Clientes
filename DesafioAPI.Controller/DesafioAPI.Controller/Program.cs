using DesafioAPI.Application.Clientes;
using DesafioAPI.Application.ManagerPorts;
using DesafioAPI.Application.Services.AutoMapper;
using DesafioAPI.Domain.Ports;
using DesafioAPI.Infra.Data;
using DesafioAPI.Infrastructure.Repositorio;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<IClienteManager, ClienteManager>();
builder.Services.AddScoped<IClientesRepository, ClienteRepositorio>();

builder.Services.AddAutoMapper(typeof(ClienteProfile).Assembly);

var dbPath = Path.Combine(Directory.GetCurrentDirectory(), "desafioapi.db");

builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseSqlite($"Data Source={dbPath}")
);

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    Console.WriteLine($"Using SQLite DB path: {db.Database.GetDbConnection().DataSource}");

    db.Database.Migrate();
}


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
