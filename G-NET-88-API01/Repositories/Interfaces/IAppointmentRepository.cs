using ClinicManagementSystem.Entities;
using ClinicManagementSystem.Repositories.Classes;

namespace ClinicManagementSystem.Repositories.Interfaces;

public interface IAppointmentRepository : IGenericRepository<Appointment, int>
{
    Task<IEnumerable<Appointment>> SearchAsync(int? doctorId, DateOnly? date, CancellationToken ct = default);
    Task<Appointment?> GetByIdWithDetailsAsync(int id, CancellationToken ct = default);
    Task<bool> HasDoctorOverlapAsync(int doctorId, DateTime start, DateTime end, CancellationToken ct = default);

}
