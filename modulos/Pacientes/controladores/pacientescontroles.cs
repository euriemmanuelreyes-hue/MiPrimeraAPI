using Microsoft.AspNetCore.Mvc;
using MiPrimeraApi.modulos.Pacientes.Dtos;
using MiPrimeraApi.modulos.Pacientes.Servicios;

namespace MiPrimeraApi.modulos.Pacientes.Controladores;

[ApiController]
[Route("/api/pacientes")]
public class PacientesController(PacienteServicio servicio) : ControllerBase {
  private readonly PacienteServicio _servicio = servicio;

  [HttpGet]
  public IActionResult Listar() {
    return Ok(_servicio.Listar());
  }

  [HttpPost]
  public IActionResult Crear(CrearPacienteDto dto) {
    return Ok(_servicio.Crear(dto));
  }
}