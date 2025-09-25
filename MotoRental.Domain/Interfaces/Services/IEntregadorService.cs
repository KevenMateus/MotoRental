using MotoRental.Domain.DTOs;
using MotoRental.Domain.Entities;

namespace MotoRental.Domain.Interfaces.Services;

public interface IEntregadorService
{
    Task<EntregadorDto> CreateAsync(CreateEntregadorDto createEntregadorDto);
    Task<EntregadorDto?> GetByIdAsync(string id);
    Task<EntregadorDto> UpdateCnhImageAsync(string id, UpdateEntregadorCnhDto updateEntregadorCnhDto);
}
