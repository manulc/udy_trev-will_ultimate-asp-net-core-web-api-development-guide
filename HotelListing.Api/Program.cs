using HotelListing.Api.Configurations;
using HotelListing.Api.Contracts;
using HotelListing.Api.Data;
using HotelListing.Api.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// Servicio que permite la conexión con la base de datos de tipo Sql Server.
// Obtenemos la cadena de conexión a la base de datos de la propiedad "HotelListingDbConnectionString" del JSON "appsettings.json".
var connectionString = builder.Configuration.GetConnectionString("HotelListingDbConnectionString");
builder.Services.AddDbContext<HotelListingDbContext>(options => options.UseSqlServer(connectionString));

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Servicio que registra nuestro Mapeador personalizado permitiendo la Inyección de Dependencias.
builder.Services.AddAutoMapper(typeof(MapperConfig));

// Servicio que crea y registra una instancia de tipo "CountriesRepository", que implementa la interfaz "ICountriesRepository", para cada petición http ("Scoped") permitiendo
// la Inyección de Dependencias.
builder.Services.AddScoped<ICountriesRepository, CountriesRepository>();
// Servicio que crea y registra una instancia de tipo "HotelsRepository", que implementa la interfaz "IHotelsRepository", para cada petición http ("Scoped") permitiendo
// la Inyección de Dependencias.
builder.Services.AddScoped<IHotelsRepository, HotelsRepository>();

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
