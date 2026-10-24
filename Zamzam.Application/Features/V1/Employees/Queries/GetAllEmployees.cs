using MediatR;
using Microsoft.EntityFrameworkCore;
using Zamzam.Application.DTOs.V1;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Domain.V1.Entites;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V1.Employees.Queries;

public record GetAllEmployeesQuery : IRequest<Result<List<EmployeeDTO>>>;
internal class GetAllEmployeesQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetAllEmployeesQuery, Result<List<EmployeeDTO>>>
{
    public async Task<Result<List<EmployeeDTO>>> Handle(GetAllEmployeesQuery query, CancellationToken cancellationToken)
    {
        var employees = await unitOfWork.Repository<Employee>().Entities
            .Where(x => !x.IsDeleted)
            .Include(x => x.Department)
            .ToListAsync();
        var emps = employees.ConvertAll(x => (EmployeeDTO)x);

        return await Result<List<EmployeeDTO>>.SuccessAsync(emps);
    }
}
