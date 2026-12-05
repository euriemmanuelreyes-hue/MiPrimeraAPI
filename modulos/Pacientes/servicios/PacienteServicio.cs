using MiPrimeraApi.modulos.Pacientes.Dtos;
using MiPrimeraApi.modulos.Pacientes.Entidades;
using MiPrimeraApi.modulos.Pacientes.Repositorios;

namespace MiPrimeraApi.modulos.Pacientes.Servicios;

public class PacienteServicio(PacienteRepositorio repositorio) {
  private readonly PacienteRepositorio _repositorio = repositorio;

  public Paciente Crear(CrearPacienteDto dto) {
    var paciente = new Paciente {
      NombreCompleto = dto.NombreCompleto,
      Cedula = dto.Cedula,
      Telefono = dto.Telefono,
      Correo = dto.Correo,
      FechaNacimiento = dto.FechaNacimiento
    };

    return _repositorio.Crear(paciente);
  }

  public List<Paciente> Listar() {
    return _repositorio.Listar();
  }
}