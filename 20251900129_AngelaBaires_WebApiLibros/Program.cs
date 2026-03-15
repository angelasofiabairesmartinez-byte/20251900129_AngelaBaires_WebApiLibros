using Microsoft.EntityFrameworkCore;
using _20251900129_AngelaBaires_WebApiLibros.Infrastructure.Context;
using _20251900129_AngelaBaires_WebApiLibros.Application.Services;
using _20251900129_AngelaBaires_WebApiLibros.Domain.Services;

var builder = WebApplication.CreateBuilder(args);

// conexión DB
builder.Services.AddDbContext<LibreriaDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<LibroAppService>();
builder.Services.AddScoped<LibroDomainService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();