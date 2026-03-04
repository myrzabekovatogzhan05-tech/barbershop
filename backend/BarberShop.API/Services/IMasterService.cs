using BarberShop.API.DTOs;

namespace BarberShop.API.Services;

public interface IMasterService
{
    Task<List<MasterDto>> GetAllMastersAsync();
    Task<MasterDto> GetMasterByIdAsync(int id);
    Task<MasterDto> CreateMasterAsync(CreateMasterDto createMasterDto);
    Task<MasterDto> UpdateMasterAsync(int id, UpdateMasterDto updateMasterDto);
    Task DeleteMasterAsync(int id);
}











