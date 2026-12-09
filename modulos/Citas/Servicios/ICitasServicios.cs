using MiPrimeraApi.modulos.Citas.Dtos;

namespace MiPrimeraApi.modulos.Citas.Servicios;

public interface IAppointmentService {
  List<AppointmentResponseDto> FindAll();
  AppointmentResponseDto? FindOne(Guid uuid);
  AppointmentResponseDto? Create(CreateAppointmentDto dto);
  AppointmentResponseDto? Patch(Guid uuid, PatchAppointmentDto dto);
  bool Delete(Guid uuid);
}
