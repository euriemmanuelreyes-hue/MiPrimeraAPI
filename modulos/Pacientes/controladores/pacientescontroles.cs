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
    return StatusCode(StatusCodes.Status201Created, _servicio.Crear(dto));
  }

  // batch: un lote de pacientes en una sola petición
  [HttpPost("batch")]
  public IActionResult CrearVarios(List<CrearPacienteDto> dtos) {
    if (dtos.Count == 0) {
      return BadRequest(new { Message = "Debe enviar por lo menos un paciente." });
    }

    return StatusCode(StatusCodes.Status201Created, _servicio.CrearVarios(dtos));
  }
}