using MiPrimeraApi.modulos.Pacientes.Entidades;

namespace MiPrimeraApi.modulos.Pacientes.Dtos;

public record RespuestaPacienteDto(
  int Id, string NombreCompleto, string Cedula, string Telefono, string Correo, DateOnly FechaNacimiento)
{
  public static RespuestaPacienteDto Desde(Paciente p) =>
    new(p.Id, p.NombreCompleto, p.Cedula, p.Telefono, p.Correo, p.FechaNacimiento);
}