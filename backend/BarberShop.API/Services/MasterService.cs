using AutoMapper;
using BarberShop.API.Data;
using BarberShop.API.DTOs;
using BarberShop.API.Models;
using BarberShop.API.Repositories;

namespace BarberShop.API.Services;

public class MasterService : IMasterService
{
    private readonly IMasterRepository _masterRepository;
    private readonly IUserRepository _userRepository;
    private readonly IServiceRepository _serviceRepository;
    private readonly ApplicationDbContext _context;
    private readonly IMapper _mapper;

    public MasterService(IMasterRepository masterRepository, IUserRepository userRepository, 
        IServiceRepository serviceRepository, ApplicationDbContext context, IMapper mapper)
    {
        _masterRepository = masterRepository;
        _userRepository = userRepository;
        _serviceRepository = serviceRepository;
        _context = context;
        _mapper = mapper;
    }

    public async Task<List<MasterDto>> GetAllMastersAsync()
    {
        var masters = await _masterRepository.GetAllAsync();
        return masters.Select(m => 
        {
            var dto = _mapper.Map<MasterDto>(m);
            // Ensure ServiceIds are populated
            if (m.MasterServices != null && m.MasterServices.Any())
            {
                dto.ServiceIds = m.MasterServices.Select(ms => ms.ServiceId).ToList();
            }
            return dto;
        }).ToList();
    }

    public async Task<MasterDto> GetMasterByIdAsync(int id)
    {
        var master = await _masterRepository.GetByIdAsync(id);
        if (master == null)
        {
            throw new Exception("Шебер табылмады");
        }
        var dto = _mapper.Map<MasterDto>(master);
        // Ensure ServiceIds are populated
        if (master.MasterServices != null && master.MasterServices.Any())
        {
            dto.ServiceIds = master.MasterServices.Select(ms => ms.ServiceId).ToList();
        }
        return dto;
    }

    public async Task<MasterDto> CreateMasterAsync(CreateMasterDto createMasterDto)
    {
        var existingUser = await _userRepository.GetByEmailAsync(createMasterDto.Email);
        if (existingUser != null)
        {
            throw new Exception("Бұл электрондық поштамен пайдаланушы қазірдің өзінде бар");
        }

        var user = new User
        {
            Email = createMasterDto.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(createMasterDto.Password),
            FirstName = createMasterDto.FirstName,
            LastName = createMasterDto.LastName,
            Phone = createMasterDto.Phone,
            Role = "master"
        };

        user = await _userRepository.CreateAsync(user);

        var master = new Master
        {
            UserId = user.Id,
            Specialization = createMasterDto.Specialization,
            Bio = createMasterDto.Bio,
            Description = createMasterDto.Description ?? string.Empty,
            Skills = createMasterDto.Skills ?? string.Empty,
            PhotoUrl = createMasterDto.PhotoUrl,
            ExperienceYears = createMasterDto.ExperienceYears,
            IsActive = true
        };

        master = await _masterRepository.CreateAsync(master);
        
        // Assign services if provided
        if (createMasterDto.ServiceIds != null && createMasterDto.ServiceIds.Any())
        {
            var masterServices = createMasterDto.ServiceIds.Select(serviceId => new Models.MasterService
            {
                MasterId = master.Id,
                ServiceId = serviceId
            }).ToList();
            _context.MasterServices.AddRange(masterServices);
            await _context.SaveChangesAsync();
        }
        
        return await GetMasterByIdAsync(master.Id);
    }

    public async Task<MasterDto> UpdateMasterAsync(int id, UpdateMasterDto updateMasterDto)
    {
        var master = await _masterRepository.GetByIdAsync(id);
        if (master == null)
        {
            throw new Exception("Шебер табылмады");
        }

        _mapper.Map(updateMasterDto, master);
        master = await _masterRepository.UpdateAsync(master);
        
        // Update services if provided
        if (updateMasterDto.ServiceIds != null)
        {
            var existingServices = _context.MasterServices.Where(ms => ms.MasterId == id).ToList();
            _context.MasterServices.RemoveRange(existingServices);
            
            var masterServices = updateMasterDto.ServiceIds.Select(serviceId => new Models.MasterService
            {
                MasterId = id,
                ServiceId = serviceId
            }).ToList();
            _context.MasterServices.AddRange(masterServices);
            await _context.SaveChangesAsync();
        }
        
        return await GetMasterByIdAsync(master.Id);
    }

    public async Task DeleteMasterAsync(int id)
    {
        await _masterRepository.DeleteAsync(id);
    }
}



