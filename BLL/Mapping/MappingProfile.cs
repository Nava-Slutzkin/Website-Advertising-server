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
                .ForMember(d => d.CategoryName, o => o.MapFrom(s => s.Category == null ? "" : s.Category.Name))
                .ReverseMap()
                .ForMember(d => d.Category, o => o.Ignore())
                .ForMember(d => d.Manager, o => o.Ignore());

            CreateMap<BusinessCreateDTO, Business>()
                .ForMember(d => d.Category, o => o.Ignore())
                .ForMember(d => d.Manager, o => o.Ignore())
                .ForMember(d => d.Files, o => o.Ignore())
                .ForMember(d => d.ServiceOrders, o => o.Ignore())
                .ForMember(d => d.Reviews, o => o.Ignore());

            CreateMap<Files, FileDTO>()
                .ForMember(d => d.Type, o => o.MapFrom(s => (int)s.Type));

            CreateMap<FileDTO, Files>()
                .ForMember(d => d.Type, o => o.MapFrom(s => (FileType)s.Type))
                .ForMember(d => d.Business, o => o.Ignore());

            CreateMap<Review, ReviewDTO>()
                .ForMember(d => d.UserName, o => o.MapFrom(s => s.User == null ? "" : s.User.Name))
                .ReverseMap()
                .ForMember(d => d.User, o => o.Ignore())
                .ForMember(d => d.Business, o => o.Ignore())
                .ForMember(d => d.BusinessOwner, o => o.Ignore());

            CreateMap<ServiceOrder, ServiceOrderDTO>();
            CreateMap<ServiceOrderDTO, ServiceOrder>()
                .ForMember(d => d.Business, o => o.Ignore())
                .ForMember(d => d.User, o => o.Ignore())
                .ForMember(d => d.Location, o => o.Ignore());

            CreateMap<User, UserDTO>();
            CreateMap<UserWriteDTO, User>();
            CreateMap<BusinessCategory, BusinessCategoryDTO>().ReverseMap();
            CreateMap<Location, LocationDTO>().ReverseMap();
            CreateMap<ProjectCategory, ProjectCategoryDTO>().ReverseMap()
                .ForMember(d => d.Project, o => o.Ignore())
                .ForMember(d => d.BusinessCategory, o => o.Ignore());

            CreateMap<Project, ProjectDTO>()
                .ForMember(d => d.BusinessCategoryIds,
                    o => o.MapFrom(s => s.ProjectCategories.Select(pc => pc.BusinessCategoryId)));

            CreateMap<ProjectDTO, Project>()
                .ForMember(d => d.ProjectCategories,
                    o => o.MapFrom(s => s.BusinessCategoryIds.Select(categoryId => new ProjectCategory
                    {
                        ProjectId = s.Id,
                        BusinessCategoryId = categoryId
                    })));
        }
    }
}