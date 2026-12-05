using MediatR;
using Microsoft.EntityFrameworkCore;
using Dream.Application.DTOs.V1;
using Dream.Application.Interfaces.Repositories;
using Dream.Domain.V1.Entites;
using Dream.Shared;

namespace Dream.Application.Features.V1.Departments.Queries;

public record GetAllDepartmentsQuery : IRequest<Result<List<DepartmentDTO>>>;
internal class GetAllDepartmentsQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetAllDepartmentsQuery, Result<List<DepartmentDTO>>>
{
    public async Task<Result<List<DepartmentDTO>>> Handle(GetAllDepartmentsQuery query, CancellationToken cancellationToken)
    {
        var departments = await unitOfWork.Repository<Department>().Entities
            .Where(x => x.IsDeleted != true)
            .ToListAsync(cancellationToken);
        var deps = departments.ConvertAll(x => (DepartmentDTO)x);
        return await Result<List<DepartmentDTO>>.SuccessAsync(deps);

    }

}
