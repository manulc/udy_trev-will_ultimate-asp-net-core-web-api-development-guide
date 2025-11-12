using System.Text;
using HotelListing.Api.Configurations;
using HotelListing.Api.Contracts;
using HotelListing.Api.Data;
using HotelListing.Api.Repositories;
using HotelListing.Api.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// Servicio que permite la conexión con la base de datos de tipo Sql Server.
// Obtenemos la cadena de conexión a la base de datos de la propiedad "HotelListingDbConnectionString" del JSON "appsettings.json".
var connectionString = builder.Configuration.GetConnectionString("HotelListingDbConnectionString");
builder.Services.AddDbContext<HotelListingDbContext>(options => options.UseSqlServer(connectionString));

// Servicio que configura Identity Core permitiendo crear usuarios y roles de usuario en el sistema o aplicación para la autenticación y autorización.
builder.Services
    //.AddIdentityCore<IdentityUser>() // Podemos configurar Identity Core usando su modelo entidad de usuario predefinido "IdentityUser".
    .AddIdentityCore<ApiUser>() // O podemos configurar Identity Core usando nuestro modelo de de entidad de usuario personalizado (debe extender de la clase base o padre "IdentityUser").
    .AddRoles<IdentityRole>() // Agregamos a la configuración soporte para Roles usando el modelo de entidad predefinido "IdentityRole" de Identity Core.
    // Token usado en el proceso de login de un usuario para almacenar el token de refresco JWT.
    .AddTokenProvider<DataProtectorTokenProvider<ApiUser>>(AuthManager.LoginProvider)
    .AddEntityFrameworkStores<HotelListingDbContext>(); // Agregamos el "Db Context" donde se crearán las tablas correspondientes de Identity Core (debe extender de la clase base o padre "identityDbContext<>").

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Servicio que agrega y configura Autenticación mediante JWT.
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme; // "Bearer"
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme; // "Bearer"
}).AddJwtBearer(options =>
{
    // Indicamos los parámetros de configuración del token JWT.
    options.TokenValidationParameters = new TokenValidationParameters()
    {
        // Validaciones a realizar cuando se reciba un JWT en la petición http.
        ValidateIssuerSigningKey = true,
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        // Fin de las validaciones.
        ClockSkew = TimeSpan.Zero, // No usamos "ClockSkew".
        ValidIssuer = builder.Configuration["JwtSettings:Issuer"], // Establece el editor de los tokens JWT, es decir, la entidad quien entrega los tokens.
        ValidAudience = builder.Configuration["JwtSettings:Audience"], // Establece la audiencia de los tokens JWT, es decir, el cliente a quien va dirigido los tokens.
        // Establece la clave de seguridad para firmar y validar los tokens JWT (en este caso, se usa clave simétrica y, por lo tanto, se usa la misma clave para la firma y para la validación).
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["JwtSettings:Key"]))
    };
});

// Servicio que registra nuestro Mapeador personalizado permitiendo la Inyección de Dependencias.
builder.Services.AddAutoMapper(typeof(MapperConfig));

// Servicio que crea y registra una instancia de tipo "CountriesRepository", que implementa la interfaz "ICountriesRepository", para cada petición http ("Scoped") permitiendo
// la Inyección de Dependencias.
builder.Services.AddScoped<ICountriesRepository, CountriesRepository>();
// Servicio que crea y registra una instancia de tipo "HotelsRepository", que implementa la interfaz "IHotelsRepository", para cada petición http ("Scoped") permitiendo
// la Inyección de Dependencias.
builder.Services.AddScoped<IHotelsRepository, HotelsRepository>();
// Servicio que crea y registra una instancia de tipo "AuthManager", que implementa la interfaz "IAuthManager", para cada petición http ("Scoped") permitiendo
// la Inyección de Dependencias (otra forma de registrar instancias equivalente a las anteriores).
builder.Services.AddScoped(typeof(IAuthManager), typeof(AuthManager));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Nota: Este middleware es necesario cuando tenemos endpoints protegidos y se necesita verificar la autenticación y la autorización (roles).
app.UseAuthorization();

app.MapControllers();

app.Run();
