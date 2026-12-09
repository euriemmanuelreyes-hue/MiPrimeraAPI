using MiPrimeraApi.modulos.Citas.Dtos;
using MiPrimeraApi.modulos.Citas.Servicios;
using Microsoft.AspNetCore.Mvc;

namespace MiPrimeraApi.modulos.Citas.Controladores;

[ApiController]
[Route("/api/citas")]
public class AppointmentController(AppointmentService appointmentService) : ControllerBase
{
    private readonly AppointmentService _appointmentService = appointmentService;

    // GET /api/citas -> 200
    [HttpGet]
    public IActionResult FindAll()
    {
        return Ok(_appointmentService.FindAll());
    }

    // GET /api/citas/{uuid} -> 200, 404
    [HttpGet("{uuid}")]
    public IActionResult FindOne(Guid uuid)
    {
        var appointment = _appointmentService.FindOne(uuid);

        if (appointment is null)
        {
            return NotFound(new { Message = "Cita no encontrada" });
        }

        return Ok(appointment);
    }


    // POST /api/citas -> 201, 400
    [HttpPost]
    public IActionResult Create(CreateAppointmentDto appointmentDto)
    {
        var appointment = _appointmentService.Create(appointmentDto);

        if (appointment is null)
        {
            return BadRequest(new { Message = "Uno o más pacientes no existen." });
        }

        return CreatedAtAction(
            nameof(FindOne),
            new { uuid = appointment.Uuid },
            appointment
        );
    }

    // PATCH /api/citas/{uuid} -> 200, 400, 404
    [HttpPatch("{uuid}")]
    public IActionResult Patch(Guid uuid, PatchAppointmentDto patchDto)
    {
        if (patchDto.DoctorName is null &&
            patchDto.StartsAt is null &&
            patchDto.Reason is null)
        {
            return BadRequest(new
            {
                Message = "Debes enviar al menos un campo para actualizar."
            });
        }


        var appointment = _appointmentService.Patch(uuid, patchDto);

        if (appointment is null)
        {
            return NotFound(new { Message = "La cita no se pudo actualizar." });
        }

        return Ok(appointment);
    }

    // DELETE /api/citas/{uuid} -> 200, 404
    [HttpDelete("{uuid}")]
    public IActionResult Delete(Guid uuid)
    {
        var deleted = _appointmentService.Delete(uuid);

        if (!deleted)
        {
            return NotFound(new { Message = "La cita no se pudo eliminar." });
        }

        return Ok();
    }
}
