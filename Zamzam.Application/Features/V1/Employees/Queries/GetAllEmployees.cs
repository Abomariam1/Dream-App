using MediatR;
using Microsoft.EntityFrameworkCore;
using Dream.Application.DTOs.V1;
using Dream.Application.Interfaces.Repositories;
using Dream.Domain.V1.Entites;
using Dream.Shared;

namespace Dream.Application.Features.V1.Employees.Queries;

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
