using AutoMapper;
using CollegeApp.Data;
using DemoNeoGovTest.Data;
using DemoNeoGovTest.Models;

namespace DemoNeoGovTest.Configurations
{
    public class AutoMapperConfig: Profile
    {
        public AutoMapperConfig()
        {
            //CreateMap<StudentDTO,Student>().ReverseMap();
            CreateMap<StudentDTO, Student>().ReverseMap()
                .ForMember(n => n.Address, opt => opt.MapFrom(n => string.IsNullOrEmpty(n.Address) ? "No address found" : n.Address));
            CreateMap<RoleDTO, Role>().ReverseMap();
            CreateMap<RolePrivilegeDTO, RolePrivilege>().ReverseMap();
            CreateMap<UserDTO, User>().ReverseMap();
            CreateMap<UserReadonlyDTO, User>().ReverseMap();
            //.AddTransform<string>(n => string.IsNullOrEmpty(n.A) ? "No address found" : n);
            //.ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
            //.ForMember(dest => dest.StudentName, opt => opt.MapFrom(src => src.StudentName))
            //.ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email))
            //.AddTransform<string>(n=>string.IsNullOrEmpty(n)?"No address found":n)
            //.ForMember(dest => dest.DOB, opt => opt.MapFrom(src => src.DOB))

        }
    }
}
