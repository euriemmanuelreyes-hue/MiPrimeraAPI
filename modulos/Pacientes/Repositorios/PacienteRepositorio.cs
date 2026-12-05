using MiPrimeraApi.Datos;
using MiPrimeraApi.modulos.Pacientes.Entidades;

namespace MiPrimeraApi.modulos.Pacientes.Repositorios;

public class PacienteRepositorio(AppDbContext appDbContext) {
  private readonly AppDbContext _appDbContext = appDbContext;

  public Paciente Crear(Paciente paciente) {
    _appDbContext.Add(paciente);
    _appDbContext.SaveChanges();

    return paciente;
  }

  public List<Paciente> Listar() {
    return _appDbContext.Pacientes.ToList();
  }
}