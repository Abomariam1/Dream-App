using Dream.Application.Interfaces.Repositories;
using Dream.Domain.V1.Entites;
using Dream.Shared;
using MediatR;

namespace Dream.Application.Features.V1.Employees.Commands.Delete;

public record EmployeeDeleteCommand(Guid Id) : IRequest<Result<Guid>>;

internal class EmployeeDeleteCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<EmployeeDeleteCommand, Result<Guid>>
{
    private readonly IUnitOfWork _unitOfWork = unitOfWork;

    public async Task<Result<Guid>> Handle(EmployeeDeleteCommand request, CancellationToken cancellationToken)
    {
        if(request == null || request.Id == Guid.Empty)
            return await Result<Guid>.FailureAsync(Guid.Empty, "لم يتم العثور على الموظف");
        var result = await _unitOfWork.Repository<Employee>().SoftDeleteAsync(request.Id);
        if(result.Department.DepName == "التحصيل")
        {
            Employee? defaultEmp = _unitOfWork.Repository<Employee>().Entities
                .Where(x => x.Department.DepName == "التحصيل" && x.Name == "محصل افتراضي")
                .FirstOrDefault();

            var villages = _unitOfWork.Repository<CollectorVillage>().Entities
                .Where(x => x.CollectorId == request.Id);
            if(villages.Any())
                foreach(var village in villages)
                {
                    village.CollectorId = defaultEmp.Id;
                    await _unitOfWork.Repository<CollectorVillage>().UpdateAsync(village);
                }
        }
        result.AddDomainEvent(new EmployeeDeleteEvent(result));
        int count = await _unitOfWork.Save(cancellationToken);
        return count > 0 ? await Result<Guid>.SuccessAsync(result.Id, $"تم حدف الموظف {result.Name}.") :
            await Result<Guid>.FailureAsync(Guid.Empty, "فشل في حذف الموظف {result.Name}. ");
    }
}
