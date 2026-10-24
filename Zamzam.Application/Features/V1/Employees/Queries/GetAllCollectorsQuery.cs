using MediatR;
using Zamzam.Application.DTOs.V1.Lite;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Domain.V1.Entites;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V1.Employees.Queries;

public record GetAllCollectorsQuery : IRequest<Result<List<EmployeeLiteDto>>>;

internal class GetAllCollectorsQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetAllCollectorsQuery, Result<List<EmployeeLiteDto>>>
{
    public async Task<Result<List<EmployeeLiteDto>>> Handle(GetAllCollectorsQuery request, CancellationToken cancellationToken)
    {
        List<EmployeeLiteDto>? employees = [.. unitOfWork.Repository<Employee>().Entities
            .Where(x => !x.IsDeleted && !x.NotActive && x.DepartmentId == 6)
            .Select(x => new EmployeeLiteDto
            {
                EmployeeId = x.Id,
                EmployeeName = x.Name
            })];

        return await Result<List<EmployeeLiteDto>>.SuccessAsync(employees);

    }
}

