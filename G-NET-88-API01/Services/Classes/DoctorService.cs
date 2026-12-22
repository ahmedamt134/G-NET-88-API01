using AutoMapper;
using ClinicManagementSystem.DTOs.Doctors;
using ClinicManagementSystem.Entities;
using ClinicManagementSystem.Exceptions;
using ClinicManagementSystem.Repositories.Interfaces;
using ClinicManagementSystem.Services.Interfaces;

namespace ClinicManagementSystem.Services.Classes;

public class DoctorService(
    IDoctorRepository doctorRepository,
    IGenericRepository<Clinic, int> clinicRepository,
    IMapper mapper
    ) : IDoctorService
{
    public async Task<IEnumerable<DoctorDto>> GetAllAsync(CancellationToken ct = default)
    {
        var doctors = await doctorRepository.GetAllWithClinicAsync(ct);
        return mapper.Map<IEnumerable<DoctorDto>>(doctors);
    }

    public async Task<DoctorDto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var doctor = await doctorRepository.GetByIdWithClinicAsync(id, ct);
        return mapper.Map<DoctorDto>(doctor);
    }

    public async Task<DoctorDto> CreateAsync(CreateDoctorDto dto, CancellationToken ct = default)
    {
        if (!await clinicRepository.AnyAsync(c => c.Id == dto.ClinicId, ct))
            throw new BadRequestException($"Clinic with id: {dto.ClinicId} does not exist.");

        if (await doctorRepository.AnyAsync(d => d.Email == dto.Email, ct))
            throw new ConflictException($"Email: {dto.Email} already exists.");

        if (await doctorRepository.AnyAsync(d => d.Phone == dto.Phone, ct))
            throw new ConflictException($"Phone: {dto.Phone} already exists.");

        var doctor = mapper.Map<Doctor>(dto);
        await doctorRepository.AddAsync(doctor, ct);

        var createdDoctor = await doctorRepository.GetByIdWithClinicAsync(doctor.Id, ct);
        return mapper.Map<DoctorDto>(createdDoctor);
    }

    public async Task<bool> UpdateAsync(int id, UpdateDoctorDto dto, CancellationToken ct = default)
    {
        var doctor = await doctorRepository.GetByIdWithClinicAsync(id, ct);
        if (doctor is null) return false;

        if (!await clinicRepository.AnyAsync(c => c.Id == dto.ClinicId, ct))
            throw new BadRequestException($"Clinic with id: {dto.ClinicId} does not exist.");

        if (await doctorRepository.AnyAsync(d => d.Email == dto.Email && d.Id != id, ct))
            throw new ConflictException($"Email: {dto.Email} already exists.");

        if (await doctorRepository.AnyAsync(d => d.Phone == dto.Phone && d.Id != id, ct))
            throw new ConflictException($"Phone: {dto.Phone} already exists.");

        if (doctor.ClinicId != dto.ClinicId)
            doctor.Clinic = null!;

        mapper.Map(dto, doctor);
        return await doctorRepository.UpdateAsync(doctor, ct) > 0;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        var doctor = await doctorRepository.GetByIdWithClinicAsync(id, ct);
        if (doctor is null) return false;

        return await doctorRepository.DeleteAsync(doctor, ct) > 0;
    }
}