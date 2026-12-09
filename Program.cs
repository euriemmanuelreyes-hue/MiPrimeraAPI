using MiPrimeraApi.Datos;
using MiPrimeraApi.Excepciones;
using MiPrimeraApi.modulos.Citas;
using Microsoft.EntityFrameworkCore;
using MiPrimeraApi.modulos.Pacientes;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddDbContext<AppDbContext>(options =>
  options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddCitasModule();
builder.Services.AddPacientesModulo();

var app = builder.Build();

app.UseMiddleware<GlobalExceptionMiddleware>();
app.MapControllers();



app.Run("http://localhost:2000");
