using Microsoft.EntityFrameworkCore;
using SistemaParqueos.AccesoDatos.Contexto;
using SistemaParqueos.AccesoDatos.Implementaciones;
using SistemaParqueos.API.Middleware;
using SistemaParqueos.Dominio.InterfacesAD;
using SistemaParqueos.Dominio.InterfazLN;
using SistemaParqueos.LogicaNegocio.Implementaciones;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Database Context
var connectionString = builder.Configuration.GetConnectionString("CadenaSQL");
builder.Services.AddDbContext<ParqueosDbContext>(options =>
    options.UseSqlServer(connectionString));

// Repositories (Acceso a Datos)
builder.Services.AddScoped<IClienteRepository, ClienteRepository>();
builder.Services.AddScoped<ITipoVehiculoRepository, TipoVehiculoRepository>();
builder.Services.AddScoped<IParqueoRepository, ParqueoRepository>();
builder.Services.AddScoped<IEspacioParqueoRepository, EspacioParqueoRepository>();
builder.Services.AddScoped<ITarifaRepository, TarifaRepository>();
builder.Services.AddScoped<IVehiculoRepository, VehiculoRepository>();
builder.Services.AddScoped<IIngresoVehiculoRepository, IngresoVehiculoRepository>();
builder.Services.AddScoped<IFacturaRepository, FacturaRepository>();

// Services (Lógica de Negocio)
builder.Services.AddScoped<IClienteService, ClienteService>();
builder.Services.AddScoped<ITipoVehiculoService, TipoVehiculoService>();
builder.Services.AddScoped<IParqueoService, ParqueoService>();
builder.Services.AddScoped<IEspacioParqueoService, EspacioParqueoService>();
builder.Services.AddScoped<ITarifaService, TarifaService>();
builder.Services.AddScoped<IVehiculoService, VehiculoService>();
builder.Services.AddScoped<IIngresoVehiculoService, IngresoVehiculoService>();
builder.Services.AddScoped<IFacturaService, FacturaService>();
builder.Services.AddScoped<IDashboardService, DashboardService>();
builder.Services.AddScoped<IAuthService, AuthService>();

// CORS Policy
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowIonicApp", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

// Configure HTTP pipeline
app.UseMiddleware<GlobalExceptionMiddleware>();

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Sistema de Gestión de Parqueos API v1");
    c.RoutePrefix = "swagger";
});

app.UseCors("AllowIonicApp");
app.UseAuthorization();
app.MapControllers();

app.Run();
