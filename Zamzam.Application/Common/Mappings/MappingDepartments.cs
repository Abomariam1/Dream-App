using AutoMapper;
using Zamzam.Application.DTOs.V1;
using Zamzam.Domain.V1.Entites;

namespace Zamzam.Application.Common.Mappings;

public class MappingDepartments: Profile
{
    public MappingDepartments()
    {
        CreateMap<Department, DepartmentDTO>()
            .ForMember(dst => dst.DepartmentName,
            src => src.MapFrom(x => x.DepName));
    }
}
