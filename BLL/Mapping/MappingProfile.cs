using AutoMapper;
using DAL.data;
using DTO;

namespace BLL.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Business, BusinessDTO>()
                .ForMember(d => d.CategoryName, o => o.MapFrom(s => s.Category.Name))
                .ReverseMap()
                .ForMember(d => d.Category, o => o.Ignore())
                .ForMember(d => d.Manager, o => o.Ignore());

            CreateMap<Files, FileDTO>()
                .ForMember(d => d.Type, o => o.MapFrom(s => (int)s.Type))
                .ReverseMap()
                .ForMember(d => d.Type, o => o.MapFrom(s => (FileType)s.Type))
                .ForMember(d => d.Business, o => o.Ignore());

            CreateMap<Review, ReviewDTO>()
                .ForMember(d => d.UserName, o => o.MapFrom(s => s.User.Name))
                .ReverseMap()
                .ForMember(d => d.User, o => o.Ignore())
                .ForMember(d => d.Business, o => o.Ignore())
                .ForMember(d => d.BusinessOwner, o => o.Ignore());

            CreateMap<ServiceOrder, ServiceOrderDTO>().ReverseMap()
                .ForMember(d => d.Business, o => o.Ignore())
                .ForMember(d => d.User, o => o.Ignore())
                .ForMember(d => d.Location, o => o.Ignore());

            CreateMap<User, UserDTO>().ReverseMap();
            CreateMap<BusinessCategory, BusinessCategoryDTO>().ReverseMap();
            CreateMap<Location, LocationDTO>().ReverseMap();

            CreateMap<Project, ProjectDTO>()
                .ForMember(d => d.BusinessCategoryIds,
                    o => o.MapFrom(s => s.ProjectCategories.Select(pc => pc.BusinessCategoryId)));
        }
    }
}