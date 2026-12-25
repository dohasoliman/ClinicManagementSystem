using AutoMapper;
using ClinicManagement.DTOs.Clinics;
using ClinicManagement.Entities;
using ClinicManagement.Exceptions;
using ClinicManagement.Repositories.Interfaces;
using ClinicManagement.Services.Interfaces;

namespace ClinicManagement.Services.Classes
{
    public class ClinicService(IGenericRepository<Clinic,int> clinicRepository, IMapper mapper) : IClinicService
    {
        public async Task<IEnumerable<ClinicDto>> GetAllAsync(CancellationToken ct = default)
        {
            var clinics = await clinicRepository.GetAllAsync(ct);
            return  mapper.Map<IEnumerable<ClinicDto>>(clinics);
        }

        public async Task<ClinicDto?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var clinic = await clinicRepository.GetById(id, ct);
            return mapper.Map<ClinicDto>(clinic);
        }

        public async Task<ClinicDto> CreateAsync(CreateClinicDto dto, CancellationToken ct = default)
        {
            if (await clinicRepository.AnyAsync(C => C.Name == dto.Name))
                throw new ConflictException($"A Clinic with this name {dto.Name} already exists");

            var clinic = mapper.Map<Clinic>(dto);
            await clinicRepository.AddAsync(clinic);
            return mapper.Map<ClinicDto>(clinic);
        }

        public async Task<bool> UpdateAsync(int id, UpdateClinicDto dto, CancellationToken ct = default)
        {
            var clinic = await clinicRepository.GetById(id, ct);
            if (clinic is null) return false;

            if (await clinicRepository.AnyAsync(C => C.Name == dto.Name && C.Id != id))
                throw new ConflictException($"A Clinic with this name {dto.Name} already exists");

            mapper.Map(dto, clinic);
            return await clinicRepository.UpdateAsync(clinic,ct) > 0 ;
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
        {
            var clinic = await clinicRepository.GetById(id, ct);
            if (clinic is null) return false;

            return await clinicRepository.DeleteAsync(clinic) > 0;
        }

        public async Task<bool> ChangeStatusAsync(int id, UpdateClinicStatusDto dto, CancellationToken ct = default)
        {
            var clinic = await clinicRepository.GetById(id, ct);
            if (clinic is null) return false;

            clinic.IsActive = dto.IsActive;
            return await clinicRepository.UpdateAsync(clinic) > 0;
        }
    }
}
