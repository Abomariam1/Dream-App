using Dream.Application.DTOs.V1.MaintenanceDetails;
using Dream.Application.Interfaces.Repositories;
using Dream.Domain.V1.Entites;
using Dream.Shared;
using MediatR;

namespace Dream.Application.Features.V1.MaintenanceDetails.Commands.Create;

public record MaintenanceDetailsCreateCommand : IRequest<Result<MaintenanceDetailDto>>
{
    public Guid MaintenanceId { get; set; }
    public Guid CandleId { get; set; }
    public int Quantity { get; set; }
    public decimal Price { get; set; }
    public DateTime MaintenanceDate { get; set; } = DateTime.Now;
    public Guid EmployeeId { get; set; }
    public string? Notes { get; set; }

}

internal class MaintenanceDetailsCreateCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<MaintenanceDetailsCreateCommand, Result<MaintenanceDetailDto>>
{
    public async Task<Result<MaintenanceDetailDto>> Handle(MaintenanceDetailsCreateCommand request, CancellationToken cancellationToken)
    {
        var maintenance = await unitOfWork.Repository<Maintenance>().GetByIdAsync(request.MaintenanceId);
        var candle = await unitOfWork.Repository<Candle>().GetByIdAsync(request.CandleId);
        var employee = await unitOfWork.Repository<Employee>().GetByIdAsync(request.EmployeeId);

        var maintenanceDetail = new MaintenanceDetail
        {
            MaintenanceId = request.MaintenanceId,
            CandleId = request.CandleId,
            Quantity = request.Quantity,
            Price = request.Price,
            MaintenanceDate = request.MaintenanceDate,
            EmployeeId = request.EmployeeId,
            Notes = request.Notes,
        };
        var result = await unitOfWork.Repository<MaintenanceDetail>().AddAsync(maintenanceDetail);

        var customerMaintenance = unitOfWork.Repository<CustomerMaintenance>().Entities
            .SingleOrDefault(x => x.MaintenanceId == request.MaintenanceId && x.CandelType == candle.CandelType);
        if(customerMaintenance == null)
            return await Result<MaintenanceDetailDto>.FailureAsync("فشل في ايجاد بيانات جهاز العميل");
        customerMaintenance.LastDate = request.MaintenanceDate;
        customerMaintenance.NextDate = request.MaintenanceDate.AddMonths(candle.LifeExpectancy);
        await unitOfWork.Repository<CustomerMaintenance>().UpdateAsync(customerMaintenance);

        int count = await unitOfWork.Save(cancellationToken);
        return count > 0 ? await Result<MaintenanceDetailDto>.SuccessAsync(new MaintenanceDetailDto()) :
            await Result<MaintenanceDetailDto>.FailureAsync("فشل في حفظ البيانات");
    }
}
