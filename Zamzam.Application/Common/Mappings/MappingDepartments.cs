using AutoMapper;
using Dream.Application.DTOs.V1;
using Dream.Domain.V1.Entites;

namespace Dream.Application.Common.Mappings;

public class MappingDepartments: Profile
{
    public MappingDepartments()
    {
        CreateMap<Department, DepartmentDTO>()
            .ForMember(dst => dst.DepartmentName,
            src => src.MapFrom(x => x.DepName));
    }
}
