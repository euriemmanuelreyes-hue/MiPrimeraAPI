using MiPrimeraApi.modulos.Pacientes.Entidades;

namespace MiPrimeraApi.modulos.Pacientes.Dtos;

public record RespuestaPacienteDto(
  Guid Uuid, string NombreCompleto, string Cedula, string Telefono, string Correo, DateOnly FechaNacimiento)
{
  public static RespuestaPacienteDto Desde(Paciente p) =>
    new(p.Uuid, p.NombreCompleto, p.Cedula, p.Telefono, p.Correo, p.FechaNacimiento);
}