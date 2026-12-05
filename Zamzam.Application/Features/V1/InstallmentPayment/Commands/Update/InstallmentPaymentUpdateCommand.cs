using Dream.Application.DTOs.V1.Installments;
using Dream.Application.Interfaces.Repositories;
using Dream.Domain.V1.Entites;
using Dream.Shared;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Dream.Application.Features.V1.InstallmentPayment.Commands.Update;

public record InstallmentPaymentUpdateCommand : IRequest<Result<InstallmentDto>>
{
    public Guid Id { get; set; }
    public Guid ProductInstallmentId { get; set; }
    public DateTime PayedOn { get; set; }
    public decimal Value { get; set; }
    public string Notes { get; set; } = string.Empty;
    public Guid EmployeeId { get; set; }
    public Guid? UpdatedBy { get; set; }
}

internal class InstallmetPaymentUpdateCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<InstallmentPaymentUpdateCommand, Result<InstallmentDto>>
{
    public async Task<Result<InstallmentDto>> Handle(InstallmentPaymentUpdateCommand request, CancellationToken cancellationToken)
    {
        Installment? payment = await unitOfWork.Repository<Installment>().GetByNameAsync(x => x.Id == request.Id);
        if(payment == null)
            return Result<InstallmentDto>.Failure("لم يتم العثور على القسط");

        var productInstallment = await unitOfWork.Repository<ProductInstallment>()
            .GetByNameAsync(x => x.Id == payment.ProductInstallmentId);

        CustomerInstallment? customerInstallment = await unitOfWork.Repository<CustomerInstallment>().Entities
            .FirstOrDefaultAsync(x => x.Id == productInstallment.CustomerInstallmentId, cancellationToken);


        if(customerInstallment == null)
            return Result<InstallmentDto>.Failure("لم يتم العثور على القسط");

        customerInstallment.Balance += (payment.Value - request.Value);
        customerInstallment.LastPayment = customerInstallment.ProductInstallments!.Select(x => x.Installments).FirstOrDefault()?.Max(x => x.PayedOn) ?? DateTime.MinValue;

        productInstallment.Balance += (payment.Value - request.Value);
        productInstallment.PayedOn = request.PayedOn;

        payment.PayedOn = request.PayedOn;
        payment.Value = request.Value;
        payment.Notes = request.Notes;
        payment.EmployeeId = request.EmployeeId;
        payment.UpdatedBy = request.UpdatedBy;
        payment.UpdatedDate = DateTime.Now;

        if(customerInstallment.Balance > 0 && customerInstallment.IsFinished)
            customerInstallment.IsFinished = false;
        else if(customerInstallment.Balance <= 0)
            customerInstallment.IsFinished = true;
        else if(customerInstallment.Balance <= 0)
        {
            customerInstallment.IsFinished = true;
        }

        Installment? orderAdded = await unitOfWork.Repository<Installment>().UpdateAsync(payment);
        var cust = await unitOfWork.Repository<CustomerInstallment>().UpdateAsync(customerInstallment);
        orderAdded.AddDomainEvent(new InstallmentPaymentUpdatedEvent(payment));

        var count = await unitOfWork.Save(cancellationToken);

        return count > 0 ? await Result<InstallmentDto>.SuccessAsync((InstallmentDto)orderAdded, $"تم تعديل القسط للعميل {payment.ProductInstallment?.CustomerInstallment?.Customer?.Name ?? ""}")
            : await Result<InstallmentDto>.SuccessAsync("فشل في تعديل القسط");
    }
}
