using AutoMapper;
using MotoRental.Domain.DTOs;
using MotoRental.Domain.Entities;
using MotoRental.Domain.Interfaces.Repositories;
using MotoRental.Domain.Interfaces.Services;

namespace MotoRental.Service.Services;

public class EntregadorService : IEntregadorService
{
    private readonly IEntregadorRepository _entregadorRepository;
    private readonly IMapper _mapper;
    private readonly IFileStorageService _fileStorageService;

    public EntregadorService(IEntregadorRepository entregadorRepository, 
                           IMapper mapper, 
                           IFileStorageService fileStorageService)
    {
        _entregadorRepository = entregadorRepository;
        _mapper = mapper;
        _fileStorageService = fileStorageService;
    }

    public async Task<EntregadorDto> CreateAsync(CreateEntregadorDto createEntregadorDto)
    {
        // Validate CNPJ uniqueness
        if (await _entregadorRepository.CnpjExistsAsync(createEntregadorDto.Cnpj))
            throw new InvalidOperationException("CNPJ already exists");

        // Validate CNH number uniqueness
        if (await _entregadorRepository.NumeroCnhExistsAsync(createEntregadorDto.NumeroCnh))
            throw new InvalidOperationException("CNH number already exists");

        var entregador = _mapper.Map<Entregador>(createEntregadorDto);
        
        // Handle CNH image if provided
        if (!string.IsNullOrEmpty(createEntregadorDto.ImagemCnh))
        {
            if (!_fileStorageService.IsValidImageFormat(createEntregadorDto.ImagemCnh))
                throw new InvalidOperationException("Invalid image format. Only PNG and BMP are allowed");

            var fileName = $"cnh_{createEntregadorDto.Identificador}_{DateTime.UtcNow:yyyyMMddHHmmss}";
            var imagePath = await _fileStorageService.SaveImageAsync(createEntregadorDto.ImagemCnh, fileName);
            entregador.UpdateCnhImage(imagePath);
        }

        var createdEntregador = await _entregadorRepository.CreateAsync(entregador);
        return _mapper.Map<EntregadorDto>(createdEntregador);
    }

    public async Task<EntregadorDto?> GetByIdAsync(string id)
    {
        var entregador = await _entregadorRepository.GetByIdAsync(id);
        if (entregador == null) return null;

        var dto = _mapper.Map<EntregadorDto>(entregador);
        
        // Load CNH image if exists
        if (!string.IsNullOrEmpty(entregador.ImagemCnhPath))
        {
            var imageBytes = await _fileStorageService.GetImageAsync(entregador.ImagemCnhPath);
            if (imageBytes != null)
            {
                dto.ImagemCnh = Convert.ToBase64String(imageBytes);
            }
        }

        return dto;
    }

    public async Task<EntregadorDto> UpdateCnhImageAsync(string id, UpdateEntregadorCnhDto updateEntregadorCnhDto)
    {
        var entregador = await _entregadorRepository.GetByIdAsync(id);
        if (entregador == null)
            throw new InvalidOperationException("Entregador not found");

        if (!_fileStorageService.IsValidImageFormat(updateEntregadorCnhDto.ImagemCnh))
            throw new InvalidOperationException("Invalid image format. Only PNG and BMP are allowed");

        // Delete old image if exists
        if (!string.IsNullOrEmpty(entregador.ImagemCnhPath))
        {
            await _fileStorageService.DeleteImageAsync(entregador.ImagemCnhPath);
        }

        // Save new image
        var fileName = $"cnh_{entregador.Identificador}_{DateTime.UtcNow:yyyyMMddHHmmss}";
        var imagePath = await _fileStorageService.SaveImageAsync(updateEntregadorCnhDto.ImagemCnh, fileName);
        
        entregador.UpdateCnhImage(imagePath);
        var updatedEntregador = await _entregadorRepository.UpdateAsync(entregador);

        return _mapper.Map<EntregadorDto>(updatedEntregador);
    }
}
