using MotoRental.Domain.DTOs;
using MotoRental.Domain.Entities;

namespace MotoRental.Domain.Interfaces.Services;

public interface IMotoService
{
    Task<MotoDto> CreateAsync(CreateMotoDto createMotoDto);
    Task<IEnumerable<MotoDto>> GetAllAsync(string? plate = null);
    Task<MotoDto?> GetByIdAsync(string id);
    Task<MotoDto> UpdatePlateAsync(string id, UpdateMotoPlateDto updateMotoPlateDto);
    Task DeleteAsync(string id);
}
