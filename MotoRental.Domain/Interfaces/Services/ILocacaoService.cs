using MotoRental.Domain.DTOs;
using MotoRental.Domain.Entities;

namespace MotoRental.Domain.Interfaces.Services;

public interface ILocacaoService
{
    Task<LocacaoDto> CreateAsync(CreateLocacaoDto createLocacaoDto);
    Task<LocacaoResponseDto?> GetByIdAsync(string id);
    Task<LocacaoResponseDto> UpdateReturnDateAsync(string id, UpdateLocacaoDevolucaoDto updateLocacaoDevolucaoDto);
}
