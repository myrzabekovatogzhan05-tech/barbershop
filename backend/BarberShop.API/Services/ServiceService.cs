using AutoMapper;
using BarberShop.API.DTOs;
using BarberShop.API.Models;
using BarberShop.API.Repositories;

namespace BarberShop.API.Services;

public class ServiceService : IServiceService
{
    private readonly IServiceRepository _serviceRepository;
    private readonly IMapper _mapper;

    public ServiceService(IServiceRepository serviceRepository, IMapper mapper)
    {
        _serviceRepository = serviceRepository;
        _mapper = mapper;
    }

    public async Task<List<ServiceDto>> GetAllServicesAsync()
    {
        var services = await _serviceRepository.GetAllAsync();
        return services.Select(s => _mapper.Map<ServiceDto>(s)).ToList();
    }

    public async Task<ServiceDto> GetServiceByIdAsync(int id)
    {
        var service = await _serviceRepository.GetByIdAsync(id);
        if (service == null)
        {
            throw new Exception("Қызмет табылмады");
        }
        return _mapper.Map<ServiceDto>(service);
    }

    public async Task<ServiceDto> CreateServiceAsync(CreateServiceDto createServiceDto)
    {
        var service = _mapper.Map<Service>(createServiceDto);
        service.IsActive = true;
        service = await _serviceRepository.CreateAsync(service);
        return _mapper.Map<ServiceDto>(service);
    }

    public async Task<ServiceDto> UpdateServiceAsync(int id, UpdateServiceDto updateServiceDto)
    {
        var service = await _serviceRepository.GetByIdAsync(id);
        if (service == null)
        {
            throw new Exception("Қызмет табылмады");
        }

        // Only update fields that are provided (not null)
        if (updateServiceDto.Name != null)
            service.Name = updateServiceDto.Name;
        if (updateServiceDto.Description != null)
            service.Description = updateServiceDto.Description;
        if (updateServiceDto.Price.HasValue)
            service.Price = updateServiceDto.Price.Value;
        if (updateServiceDto.DurationMinutes.HasValue)
            service.DurationMinutes = updateServiceDto.DurationMinutes.Value;
        if (updateServiceDto.PhotoUrl != null)
            service.PhotoUrl = updateServiceDto.PhotoUrl;
        if (updateServiceDto.IsActive.HasValue)
            service.IsActive = updateServiceDto.IsActive.Value;

        service = await _serviceRepository.UpdateAsync(service);
        return _mapper.Map<ServiceDto>(service);
    }

    public async Task DeleteServiceAsync(int id)
    {
        await _serviceRepository.DeleteAsync(id);
    }
}



