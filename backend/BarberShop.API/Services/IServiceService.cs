using BarberShop.API.DTOs;

namespace BarberShop.API.Services;

public interface IServiceService
{
    Task<List<ServiceDto>> GetAllServicesAsync();
    Task<ServiceDto> GetServiceByIdAsync(int id);
    Task<ServiceDto> CreateServiceAsync(CreateServiceDto createServiceDto);
    Task<ServiceDto> UpdateServiceAsync(int id, UpdateServiceDto updateServiceDto);
    Task DeleteServiceAsync(int id);
}











