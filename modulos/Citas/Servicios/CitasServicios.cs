using MiPrimeraApi.Excepciones;
using MiPrimeraApi.modulos.Citas.Dtos;
using MiPrimeraApi.modulos.Citas.Entidades;
using MiPrimeraApi.modulos.Citas.Repositorios;
using MiPrimeraApi.modulos.Pacientes.Dtos;
using MiPrimeraApi.modulos.Pacientes.Repositorios;

namespace MiPrimeraApi.modulos.Citas.Servicios;

public class AppointmentService(
    AppointmentRepository appointmentRepository,
    PacienteRepositorio pacienteRepositorio
) : IAppointmentService
{
    public readonly AppointmentRepository _appointmentRepository = appointmentRepository;
    public readonly PacienteRepositorio _pacienteRepositorio = pacienteRepositorio;

    public List<AppointmentResponseDto> FindAll()
    {
        return _appointmentRepository.FindAll()
            .Select(ToResponse)
            .ToList();
    }

    public AppointmentResponseDto? FindOne(Guid uuid)
    {
        var appointment = _appointmentRepository.FindOne(uuid);

        return appointment is null ? null : ToResponse(appointment);
    }

    public AppointmentResponseDto Create(CreateAppointmentDto dto)
    {
        var pacientes = _pacienteRepositorio.ObtenerPorUuids(
            new List<Guid> { dto.PacienteUuid }
        );

        if (pacientes.Count != 1)
        {
            throw new NotFoundException("El paciente indicado no existe.");
        }

        var paciente = pacientes[0];

        var appointment = new Appointment
        {
            PacienteId = paciente.Id,
            Paciente = paciente,
            DoctorName = dto.DoctorName.Trim(),
            StartsAt = DateTime.SpecifyKind(dto.StartsAt, DateTimeKind.Utc),
            Reason = dto.Reason.Trim()
        };

        return ToResponse(_appointmentRepository.Create(appointment));
    }

    public AppointmentResponseDto? Patch(Guid uuid, PatchAppointmentDto dto)
    {
        var appointment = _appointmentRepository.FindOne(uuid);

        if (appointment is null)
        {
            return null;
        }

        if (dto.DoctorName is not null)
            appointment.DoctorName = dto.DoctorName.Trim();

        if (dto.StartsAt is not null)
            appointment.StartsAt = DateTime.SpecifyKind(
                dto.StartsAt.Value,
                DateTimeKind.Utc
            );

        if (dto.Reason is not null)
            appointment.Reason = dto.Reason.Trim();

        return ToResponse(_appointmentRepository.Update(appointment));
    }

    public bool Delete(Guid uuid)
    {
        var appointment = _appointmentRepository.FindOne(uuid);

        if (appointment is null)
            return false;

        _appointmentRepository.Delete(appointment);

        return true;
    }

    private static AppointmentResponseDto ToResponse(Appointment appointment)
    {
        return new AppointmentResponseDto
        {
            Uuid = appointment.Uuid,
            DoctorName = appointment.DoctorName,
            StartsAt = appointment.StartsAt,
            Reason = appointment.Reason,
            Paciente = RespuestaPacienteDto.Desde(appointment.Paciente)
        };
    }
}