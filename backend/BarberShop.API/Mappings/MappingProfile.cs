using AutoMapper;
using BarberShop.API.DTOs;
using BarberShop.API.Models;

namespace BarberShop.API.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // User mappings
        CreateMap<User, UserDto>();

        // Service mappings
        CreateMap<Service, ServiceDto>();
        CreateMap<CreateServiceDto, Service>();
        CreateMap<UpdateServiceDto, Service>()
            .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

        // Master mappings
        CreateMap<Master, MasterDto>()
            .ForMember(dest => dest.FirstName, opt => opt.MapFrom(src => src.User.FirstName))
            .ForMember(dest => dest.LastName, opt => opt.MapFrom(src => src.User.LastName))
            .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.User.Email))
            .ForMember(dest => dest.Phone, opt => opt.MapFrom(src => src.User.Phone))
            .ForMember(dest => dest.ServiceIds, opt => opt.MapFrom(src => src.MasterServices.Select(ms => ms.ServiceId).ToList()));

        CreateMap<UpdateMasterDto, Master>()
            .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

        // Booking mappings
        CreateMap<Booking, BookingDto>()
            .ForMember(dest => dest.ClientName, opt => opt.MapFrom(src => !string.IsNullOrEmpty(src.ClientName) ? src.ClientName : (src.Client != null ? $"{src.Client.FirstName} {src.Client.LastName}" : "Unknown")))
            .ForMember(dest => dest.ClientPhone, opt => opt.MapFrom(src => !string.IsNullOrEmpty(src.ClientPhone) ? src.ClientPhone : (src.Client != null ? src.Client.Phone : "")))
            .ForMember(dest => dest.MasterName, opt => opt.MapFrom(src => src.Master != null && src.Master.User != null ? $"{src.Master.User.FirstName} {src.Master.User.LastName}" : "Unknown"))
            .ForMember(dest => dest.ServiceName, opt => opt.MapFrom(src => src.Service != null ? src.Service.Name : "Unknown"))
            .ForMember(dest => dest.ServicePrice, opt => opt.MapFrom(src => src.Service != null ? src.Service.Price : 0));

        CreateMap<CreateBookingDto, Booking>();

        // WorkHours mappings
        CreateMap<WorkHours, WorkHoursDto>();
        CreateMap<CreateWorkHoursDto, WorkHours>();
    }
}


