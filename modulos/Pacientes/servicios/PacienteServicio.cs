using MiPrimeraApi.Excepciones;
using MiPrimeraApi.modulos.Pacientes.Dtos;
using MiPrimeraApi.modulos.Pacientes.Entidades;
using MiPrimeraApi.modulos.Pacientes.Repositorios;

namespace MiPrimeraApi.modulos.Pacientes.Servicios;

public class PacienteServicio(PacienteRepositorio repositorio) {
  private readonly PacienteRepositorio _repositorio = repositorio;

  public RespuestaPacienteDto Crear(CrearPacienteDto dto) {
    return RespuestaPacienteDto.Desde(_repositorio.Crear(ADominio(dto)));
  }

  public List<RespuestaPacienteDto> CrearVarios(List<CrearPacienteDto> dtos) {
    if (dtos.Count == 0) {
      throw new BadRequestException("Debe existir por lo menos un paciente");
    }

    var creados = _repositorio.CrearVarios(dtos.Select(ADominio).ToList());

    return creados.Select(RespuestaPacienteDto.Desde).ToList();
  }

  public List<RespuestaPacienteDto> Listar() {
    return _repositorio.Listar().Select(RespuestaPacienteDto.Desde).ToList();
  }

  private static Paciente ADominio(CrearPacienteDto dto) => new() {
    NombreCompleto = dto.NombreCompleto.Trim(),
    Cedula = dto.Cedula.Trim(),
    Telefono = dto.Telefono.Trim(),

    Correo = dto.Correo.Trim(),
    FechaNacimiento = dto.FechaNacimiento
  };
}