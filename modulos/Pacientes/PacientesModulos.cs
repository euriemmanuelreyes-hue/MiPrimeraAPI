using MiPrimeraApi.modulos.Pacientes.Repositorios;
using MiPrimeraApi.modulos.Pacientes.Servicios;

namespace MiPrimeraApi.modulos.Pacientes;

public static class PacientesModulos {
  public static IServiceCollection AddPacientesModulo(this IServiceCollection services) {
    services.AddScoped<PacienteRepositorio>();
    services.AddScoped<PacienteServicio>();

    return services;
  }
}
