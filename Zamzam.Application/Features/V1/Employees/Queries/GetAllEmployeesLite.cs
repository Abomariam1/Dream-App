using MediatR;
using Zamzam.Application.DTOs.V1.Lite;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Domain.V1.Entites;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V1.Employees.Queries;

public record GetAllEmployeesLite : IRequest<Result<List<EmployeeLiteDto>>>;

internal class GetAllEmployeesLiteHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetAllEmployeesLite, Result<List<EmployeeLiteDto>>>
{
    public async Task<Result<List<EmployeeLiteDto>>> Handle(GetAllEmployeesLite request, CancellationToken cancellationToken)
    {
        List<EmployeeLiteDto>? employees = [.. unitOfWork.Repository<Employee>().Entities
            .Where(x => !x.IsDeleted && !x.NotActive)
            .Select(x => new EmployeeLiteDto
            {
                DepartmentId = x.DepartmentId,
                EmployeeId = x.Id,
                EmployeeName = x.Name,
            })];

        return await Result<List<EmployeeLiteDto>>.SuccessAsync(employees);

    }
}

