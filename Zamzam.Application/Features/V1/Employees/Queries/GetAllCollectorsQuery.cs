using Dream.Application.DTOs.V1.Lite;
using Dream.Application.Interfaces.Repositories;
using Dream.Domain.V1.Entites;
using Dream.Shared;
using MediatR;

namespace Dream.Application.Features.V1.Employees.Queries;

public record GetAllCollectorsQuery : IRequest<Result<List<EmployeeLiteDto>>>;

internal class GetAllCollectorsQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetAllCollectorsQuery, Result<List<EmployeeLiteDto>>>
{
    public async Task<Result<List<EmployeeLiteDto>>> Handle(GetAllCollectorsQuery request, CancellationToken cancellationToken)
    {
        List<EmployeeLiteDto>? employees = [.. unitOfWork.Repository<Employee>().Entities
            .Where(x => !x.IsDeleted && x.IsActive && x.Department.DepName == "التحصيل")
            .Select(x => new EmployeeLiteDto
            {
                EmployeeId = x.Id,
                EmployeeName = x.Name
            })];

        return await Result<List<EmployeeLiteDto>>.SuccessAsync(employees);

    }
}

