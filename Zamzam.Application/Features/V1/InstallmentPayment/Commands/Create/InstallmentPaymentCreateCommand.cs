using Dream.Application.DTOs.V1.Installments;
using Dream.Application.Interfaces.Repositories;
using Dream.Domain.V1.Entites;
using Dream.Shared;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Dream.Application.Features.V1.InstallmentPayment.Commands.Create;

public record InstallmentPaymentCreateCommand : IRequest<Result<InstallmentDto>>
{
    public Guid ProductInstallmentId { get; set; }
    public DateTime PayedOn { get; set; }
    public required decimal Value { get; set; }
    [MaxLength(100)]
    public string Notes { get; set; } = string.Empty;
    public required Guid EmployeeId { get; set; }
    public Guid? CreatedBy { get; set; } = Guid.Empty;
}

internal class InstallmentPaymentCreateCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<InstallmentPaymentCreateCommand, Result<InstallmentDto>>
{
    public async Task<Result<InstallmentDto>> Handle(InstallmentPaymentCreateCommand request, CancellationToken cancellationToken)
    {
        ProductInstallment? currentProductInstallment = await unitOfWork.Repository<ProductInstallment>().Entities
            .Include(x => x.Installments)
            .FirstOrDefaultAsync(x => x.Id == request.ProductInstallmentId, cancellationToken);

        if(currentProductInstallment == null || currentProductInstallment.Id == Guid.Empty)
            return await Result<InstallmentDto>.FailureAsync("لم يتم ايجاد العميل في التحصيل");

        var customerInstallment = await unitOfWork.Repository<CustomerInstallment>().GetByIdAsync(currentProductInstallment.CustomerInstallmentId);
        //var employee = await unitOfWork.Repository<Employee>().GetByIdAsync(request.RecipientId);

        Installment? payment = new()
        {
            Id = Guid.CreateVersion7(),
            PayedOn = request.PayedOn,
            Value = request.Value,
            Notes = request.Notes,
            EmployeeId = request.EmployeeId,
            ProductInstallmentId = currentProductInstallment.Id,
            CreatedBy = request.CreatedBy,
            CreatedDate = DateTime.Now
        };

        currentProductInstallment.Balance -= payment.Value;
        currentProductInstallment.PayedOn = currentProductInstallment.Installments.Count == 0 ?
                payment.PayedOn.Date :
                currentProductInstallment.Installments.Max(x => x.PayedOn).Date > payment.PayedOn.Date ?
                currentProductInstallment.Installments.Max(x => x.PayedOn).Date
                : payment.PayedOn.Date;

        customerInstallment.LastPayment = currentProductInstallment.Installments.Count == 0 ?
                payment.PayedOn.Date :
                currentProductInstallment.Installments.Max(x => x.PayedOn).Date > payment.PayedOn.Date ?
                currentProductInstallment.Installments.Max(x => x.PayedOn).Date
                : payment.PayedOn.Date;
        if(currentProductInstallment.Balance > 0)
            currentProductInstallment.Installments?.Add(payment);
        customerInstallment.Balance -= payment.Value;

        //productInstallment.Installments?.Add(payment);
        CustomerInstallment? updated = unitOfWork.Repository<CustomerInstallment>().Update(customerInstallment);
        var productInstallmentUpdated = unitOfWork.Repository<ProductInstallment>().Update(currentProductInstallment);
        var paymentAdded = unitOfWork.Repository<Installment>().Add(payment);

        if(updated == null)
            return await Result<InstallmentDto>.FailureAsync("القسط لم يضاف");

        payment.AddDomainEvent(new InstallmentPaymentCreatedEvent(payment));

        int count = await unitOfWork.Save(cancellationToken);
        return count > 0 ? await Result<InstallmentDto>.SuccessAsync((InstallmentDto)payment, $"تم اضافة قسط للعميل ")
            : await Result<InstallmentDto>.FailureAsync("فشل في اضافة القسط");
    }
}
