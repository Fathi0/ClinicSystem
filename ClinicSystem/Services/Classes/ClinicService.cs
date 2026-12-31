using AutoMapper;
using ClinicSystem.DTOs.ClicnicDtos;
using ClinicSystem.Entites;
using ClinicSystem.Repository.Interfaces;
using ClinicSystem.Services.Interfaces;

namespace ClinicSystem.Services.Classes
{
    public class ClinicService(IGenaricRepository<Clinic, int> clinicRepository, IMapper mapper) : IClinicService
    {
        public async Task<IEnumerable<ClinicDto>> GetAllAsync(CancellationToken ct = default)
        {
            var clincis = await clinicRepository.GetAllAsync(ct);
            return mapper.Map<IEnumerable<ClinicDto>>(clincis);
        }
        public async Task<ClinicDto?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var clinic = await clinicRepository.GetByIdAsync(id, ct);
            return mapper.Map<ClinicDto>(clinic);
        }
        public async Task<ClinicDto> CreateAsync(CreateClinicDto dto, CancellationToken ct = default)
        {
            var clinc = mapper.Map<Clinic>(dto);
            await clinicRepository.AddAsync(clinc);
            return mapper.Map<ClinicDto>(clinc);
        }
        public async Task<bool> UpdateAsync(int id, UpdateClinicDto dto, CancellationToken ct = default)
        {
            var clinc = await clinicRepository.GetByIdAsync(id, ct);
            if (clinc is null) return false;
            mapper.Map(dto, clinc);
            return await clinicRepository.UpdateAsync(clinc) > 0;

        }
        public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
        {
            var clinc = await clinicRepository.GetByIdAsync(id, ct);
            if (clinc is null) return false;
            return await clinicRepository.DeleteAsync(clinc) > 0;
        }
        public async Task<bool> ChangeStatusAsync(int id, UpdateClinicStatusDto dto, CancellationToken ct = default)
        {
            var clinc = await clinicRepository.GetByIdAsync(id, ct);
            if (clinc is null) return false;
            clinc.IsActive = dto.IsActive;
            return await clinicRepository.UpdateAsync(clinc) > 0;
        }
    }
}
