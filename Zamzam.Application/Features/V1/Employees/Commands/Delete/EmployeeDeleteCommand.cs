using MediatR;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Domain.V1.Entites;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V1.Employees.Commands.Delete;

public record EmployeeDeleteCommand(int Id) : IRequest<Result<int>>;

internal class EmployeeDeleteCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<EmployeeDeleteCommand, Result<int>>
{
    private readonly IUnitOfWork _unitOfWork = unitOfWork;

    public async Task<Result<int>> Handle(EmployeeDeleteCommand request, CancellationToken cancellationToken)
    {
        if(request == null || request.Id <= 0)
            return await Result<int>.FailureAsync(0, "لم يتم العثور على الموظف");
        var result = await _unitOfWork.Repository<Employee>().SoftDeleteAsync(request.Id);
        if(result.DepartmentId == 6)
        {

            var villages = _unitOfWork.Repository<CollectorVillage>().Entities
                .Where(x => x.CollectorId == request.Id);
            if(villages.Any())
                foreach(var village in villages)
                {
                    village.CollectorId = 64;
                    await _unitOfWork.Repository<CollectorVillage>().UpdateAsync(village);
                }
        }
        result.AddDomainEvent(new EmployeeDeleteEvent(result));
        int count = await _unitOfWork.Save(cancellationToken);
        return count > 0 ? await Result<int>.SuccessAsync(count, $"تم حدف الموظف {result.Name}.") :
            await Result<int>.FailureAsync("فشل في حذف الموظف {result.Name}. ");
    }
}
