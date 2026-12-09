using Microsoft.EntityFrameworkCore;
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

  public List<Paciente> CrearVarios(List<Paciente> pacientes) {
    _appDbContext.AddRange(pacientes);
    _appDbContext.SaveChanges();

    return pacientes;
  }

  public List<Paciente> Listar() {
    return _appDbContext.Pacientes.AsNoTracking().ToList();
  }

  public List<Paciente> ObtenerPorUuids(List<Guid> uuids) {
    return _appDbContext.Pacientes.Where(p => uuids.Contains(p.Uuid)).ToList();
  }
}