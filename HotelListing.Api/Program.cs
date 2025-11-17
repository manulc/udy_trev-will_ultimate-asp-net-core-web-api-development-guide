using System.Text;
using HotelListing.Api.Core.Configurations;
using HotelListing.Api.Data;
using HotelListing.Api.Core.Middlewares;
using HotelListing.Api.Core.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Versioning;
using Microsoft.AspNetCore.OData;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Serilog;
using HotelListing.Api.Core.Contracts;
using HotelListing.Api.Core.Repositories;
using Microsoft.OpenApi.Models;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using System.Text.Json;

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
    .AddTokenProvider<DataProtectorTokenProvider<ApiUser>>(AuthManagerService.LoginProvider)
    .AddEntityFrameworkStores<HotelListingDbContext>(); // Agregamos el "Db Context" donde se crearán las tablas correspondientes de Identity Core (debe extender de la clase base o padre "identityDbContext<>").

// Agrega y configura OData en los controladores.
// En este caso, habilitamos las opciones de seleccionar (query $select), filtrar (query $filter) y ordenar (query $orderby) los datos devueltos por los controladores mediante queries en las urls de las peticiones http.
builder.Services.AddControllers().AddOData(options => options.Select().Filter().OrderBy());


// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    // Opcionalmente, podemos configurar Swagger.
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "Hotel Listing API", Version = "v1" });

    // Agrega un botón en la documentación para poder establecer el token JWT.
    // "JwtBearerDefaults.AuthenticationScheme" = "Bearer".
    options.AddSecurityDefinition(JwtBearerDefaults.AuthenticationScheme, new OpenApiSecurityScheme
    {
        Description = @"JWT Authorization header using the Bearer scheme.
                      Enter 'Bearer' [space] and then yout token in text input below.
                      Example: 'Bearer 1234abcdef'.",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme =  JwtBearerDefaults.AuthenticationScheme // "Bearer"
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = JwtBearerDefaults.AuthenticationScheme // "Bearer"
                },
                Scheme = "0auth2",
                Name = JwtBearerDefaults.AuthenticationScheme, // "Bearer"
                In = ParameterLocation.Header
            },
            new List<string>()
        }
    });
});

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

// Servicio que crea y registra una instancia de tipo "CountryService", que implementa la interfaz "ICountryService", para cada petición http ("Scoped") permitiendo
// la Inyección de Dependencias.
builder.Services.AddScoped<ICountryService, CountryService>();
// Servicio que crea y registra una instancia de tipo "HotelService", que implementa la interfaz "IHotelService", para cada petición http ("Scoped") permitiendo
// la Inyección de Dependencias.
builder.Services.AddScoped<IHotelService, HotelService>();
// Servicio que crea y registra una instancia de tipo "AuthManagerService", que implementa la interfaz "IAuthManagerService", para cada petición http ("Scoped") permitiendo
// la Inyección de Dependencias (otra forma de registrar instancias equivalente a las anteriores).
builder.Services.AddScoped(typeof(IAuthManagerService), typeof(AuthManagerService));

// Servicio para configurar CORS.
// En este caso, configuramos una política de CORS llamada "AllowAll" que permite cualquier origen, cualquier método y cualquier cabecera.
builder.Services.AddCors(options =>
    options.AddPolicy("AllowAll", policy => policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader()));

// Servicio que permite el versionado de la API y lo configura.
builder.Services.AddApiVersioning(options =>
{
    options.AssumeDefaultVersionWhenUnspecified = true; // Si no especifica la versión de la API en la petición http, utiliza la versión por defecto indicada abajo.
    options.DefaultApiVersion = new Microsoft.AspNetCore.Mvc.ApiVersion(1, 0); // Versión por defecto -> 1.0.
    options.ReportApiVersions = true;
    // Posibilidades de indicar la versión de la API que se desea usar.
    options.ApiVersionReader = ApiVersionReader.Combine(
        new QueryStringApiVersionReader("api-version"), // "http://...?api-version=<version>".
        new HeaderApiVersionReader("X-Version"), // Mandar la cabecera "X-Version" con la versión deseada en la petición http.
        new MediaTypeApiVersionReader("ver") // Cabecera "accept: <media-type>; ver=<version>;".
    );
});

// Servicio que permite el versionado de la API a través de la url de la petición http.
builder.Services.AddVersionedApiExplorer(options =>
{
    options.GroupNameFormat = "'v'VVV"; // Formato del versionado de la API que debe aparecer en la url de la petición http (Ej: v2 o v2.0 o v2.0.0).
    options.SubstituteApiVersionInUrl = true;
});

// Configuramos Serilog para que escriba los logs en concola y lea su configuración del archivo de configuraciones "appsettings.json".
builder.Host.UseSerilog((context, loggerConf) =>
    loggerConf.WriteTo.Console().ReadFrom.Configuration(context.Configuration));

// Servicio para configurar y agregar caché para las respuestas de las peticiones http.
builder.Services.AddResponseCaching(options =>
{
    options.MaximumBodySize = 1024; // 1 MB. -> Tamaño total de la caché.
    options.UseCaseSensitivePaths = true; // Por ej: Distingue entre la ruta "api/hotels" y la ruta "api/Hotels".
}); 

// Servicio que habilita un endpoint (el que le pasemos al middleware) para realizar comprobaciones de salud.
// Por defecto, se registra la comprobación de salud por defecto, pero opcionalmente podemos registrar nuestras propias comprobaciones de salud personalizadas.
builder.Services.AddHealthChecks()
    // Aquí registramos una comprobación de salud personalizada indicando la clase que implementa nuestra comprobación y un nombre.
    // En cada registro, podemos crear tags que nos permiten filtrar o seleccionar aquellas comprobaciones de salud que queremos verificar.
    // En cada registro, también podemos indicar el estado de fallo en caso de que la verificación no sea satisfactoria.
    .AddCheck<CustomHealthCheck>("My Custom Health Check", tags: new string[] {"custom"}, failureStatus: HealthStatus.Degraded)
    // Registra la comprobación de salud de la base de datos SqlServer.
    .AddSqlServer(connectionString, tags: new string[] {"database"}) // Requiere instalar el paquete "AspNetCore.HealthChecks.SqlServer".
    // Registra la comprobación de salud de la conexión a la base de datos.
    .AddDbContextCheck<HotelListingDbContext>(tags: new[] {"database"}); // Requiere instalar el paquete "Microsoft.Extensions.Diagnostics.HealthChecks.EntityFrameworkCore".

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    // Por defecto, Swagger solo se habilita para el entorno de Desarrollo.
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Si queremos habilitar Swagger en todos los entornos (Desarrollo y Producción).
//app.UseSwagger();
//app.UseSwaggerUI();

// Middleware de Serilog que crea logs automáticamente para cada petición http.
app.UseSerilogRequestLogging();

// Middleware que habilita un endpoint para verificar comprobaciones de salud registradas cuando se lanzan peticiones http Get sobre éste.
// Opcionalmente, podemos indicar configuraciones del middleware creando una instancia de la clase "HealthCheckOptions".
app.UseHealthChecks("/customhealthcheck", new HealthCheckOptions
{
    Predicate = healtcheck => healtcheck.Tags.Contains("custom"), // Filtro que solo realiza las comprobaciones de salud registradas que tiene tags con la palabra "custom".
    // Podemos establecer los estados de respuesta http para cada uno de los estados de salud.
    ResultStatusCodes =
    {
        [HealthStatus.Healthy] = StatusCodes.Status200OK,
        [HealthStatus.Unhealthy] = StatusCodes.Status503ServiceUnavailable,
        [HealthStatus.Degraded] = StatusCodes.Status200OK
    },
    // Podemos establecer también el formato de la respuesta http.
    ResponseWriter = WriteResponse
});

// Opcionalmente, también podemos habilitar más de un endpoint para realizar comprobaciones de salud.
app.UseHealthChecks("/health"); // En este caso, se verificarán todas las comprobaciones de salud registradas en el servicio.

// Middleware que habilita un endpoint para verificar comprobaciones de salud registradas relacionadas con la base de datos.
app.UseHealthChecks("/databasehealthcheck", new HealthCheckOptions
{
    Predicate = healtcheck => healtcheck.Tags.Contains("database"), // Filtro que solo realiza las comprobaciones de salud registradas que tiene tags con la palabra "database".
    // Podemos establecer los estados de respuesta http para cada uno de los estados de salud.
    ResultStatusCodes =
    {
        [HealthStatus.Healthy] = StatusCodes.Status200OK,
        [HealthStatus.Unhealthy] = StatusCodes.Status503ServiceUnavailable,
        [HealthStatus.Degraded] = StatusCodes.Status200OK
    },
    // Podemos establecer también el formato de la respuesta http.
    ResponseWriter = WriteResponse
});

// Middleware que habilita un endpoint para verificar todas las comprobaciones de salud registradas.
app.UseHealthChecks("/allhealthcheck", new HealthCheckOptions
{
    // Podemos establecer los estados de respuesta http para cada uno de los estados de salud.
    ResultStatusCodes =
    {
        [HealthStatus.Healthy] = StatusCodes.Status200OK,
        [HealthStatus.Unhealthy] = StatusCodes.Status503ServiceUnavailable,
        [HealthStatus.Degraded] = StatusCodes.Status200OK
    },
    // Podemos establecer también el formato de la respuesta http.
    ResponseWriter = WriteResponse
});

// Usamos nuestro middleware personalizado que maneja globalmente las excepciones.
app.UseMiddleware<GlobalExceptionHandlerMiddleware>();

app.UseHttpsRedirection();

// Middleware para habilitar CORS usando la política de CORS configurada "AllowAll".
app.UseCors("AllowAll");

// Middleware para usar la caché.
app.UseResponseCaching();

// Middleware personalizado.
app.Use(async (httpContext, next) =>
{
    // Agrega en la respuesta de cada petición http una cabecera de control de la caché (Por ej: "cache-control: public,max-age=10").
    httpContext.Response.GetTypedHeaders().CacheControl = new Microsoft.Net.Http.Headers.CacheControlHeaderValue()
    {
        Public = true, // Indica que la caché es pública.
        // Máximo tiempo que estarán los datos en la caché, o dicho de otra forma, cada 10 seg se refrescará la caché con los nuevos datos de la base de datos.
        MaxAge = TimeSpan.FromSeconds(10)
    };

    // Establece "Accept-Encoding" en la cabecera "vary" de la respuesta de la petición http (vary: Accept-Encoding).
    httpContext.Response.Headers[Microsoft.Net.Http.Headers.HeaderNames.Vary] = new string[] { "Accept-Encoding" };

    // Cede el control al siguiente middleware de la cadena.
    await next();
});

// Nota: Este middleware es necesario cuando tenemos endpoints protegidos y se necesita verificar la autenticación y la autorización (roles).
app.UseAuthorization();

app.MapControllers();

app.Run();

// Construye un Json personalizado para las respuestas http de las comprobaciones de salud.
static Task WriteResponse(HttpContext httpContext, HealthReport healthReport)
{
    httpContext.Response.ContentType = "application/json; charset=utf-8";

    JsonWriterOptions jsonWriterOptions = new JsonWriterOptions { Indented = true };

    using MemoryStream memoryStream = new MemoryStream();
    using (Utf8JsonWriter utf8JsonWriter = new Utf8JsonWriter(memoryStream, jsonWriterOptions))
    {
        utf8JsonWriter.WriteStartObject();
        utf8JsonWriter.WriteString("status", healthReport.Status.ToString());
        utf8JsonWriter.WriteStartObject("results");

        foreach (var healthReportEntry in healthReport.Entries)
        {
            utf8JsonWriter.WriteStartObject(healthReportEntry.Key);
            utf8JsonWriter.WriteString("status", healthReportEntry.Value.Status.ToString());
            utf8JsonWriter.WriteString("description", healthReportEntry.Value.Description);

            utf8JsonWriter.WriteStartObject("data");
            foreach (var item in healthReportEntry.Value.Data)
            {
                utf8JsonWriter.WritePropertyName(item.Key);

                JsonSerializer.Serialize(utf8JsonWriter, item.Value, item.Value.GetType() ?? typeof(object));
            }

            utf8JsonWriter.WriteEndObject();
            utf8JsonWriter.WriteEndObject();
        }

        utf8JsonWriter.WriteEndObject();
        utf8JsonWriter.WriteEndObject();
    }

    return httpContext.Response.WriteAsync(Encoding.UTF8.GetString(memoryStream.ToArray()));
}


// Podemos crear nuestro comprobador de salud de la API personalizado en vez de usar el por defecto.
// Para ello, basta con crear una clase que implemente la interfaz "IHealthCheck".
class CustomHealthCheck : IHealthCheck
{
    public Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        bool isHealthy = true;

        /* Aquí va la lógica de nuestras comprobaciones personalizadas.  */

        // Si todas nuestras comprobaciones son exitosas, devolvemos un estado Healthy con un mensaje personalizado de éxtio.
        if (isHealthy)
            return Task.FromResult(HealthCheckResult.Healthy("All systems are looking good"));

        // En caso contrario, devolvemos un estado Unhealthy con un mensaje personalizado de fallo.
        return Task.FromResult(new HealthCheckResult(context.Registration.FailureStatus, "System Unhealthy"));
    }
}
