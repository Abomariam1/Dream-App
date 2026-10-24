using MediatR;
using Microsoft.EntityFrameworkCore;
using Zamzam.Application.DTOs.V1;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Domain.V1.Entites;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V1.Departments.Queries;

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
