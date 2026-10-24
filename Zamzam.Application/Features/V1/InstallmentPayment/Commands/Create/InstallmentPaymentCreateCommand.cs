using MediatR;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using Zamzam.Application.DTOs.V1.Installments;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Domain.V1.Entites;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V1.InstallmentPayment.Commands.Create;

public record InstallmentPaymentCreateCommand : IRequest<Result<InstallmentDto>>
{
    public int CustomerInstallmentId { get; set; }
    public DateTime PayedOn { get; set; }
    public required decimal Value { get; set; }
    [MaxLength(100)]
    public string Notes { get; set; } = string.Empty;
    public required int EmployeeId { get; set; }
    public string? CreatedBy { get; set; } = string.Empty;
}

internal class InstallmentPaymentCreateCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<InstallmentPaymentCreateCommand, Result<InstallmentDto>>
{
    public async Task<Result<InstallmentDto>> Handle(InstallmentPaymentCreateCommand request, CancellationToken cancellationToken)
    {
        CustomerInstallment? customerInstallment = await unitOfWork.Repository<CustomerInstallment>().Entities
            .Include(x => x.Installments)
            .FirstOrDefaultAsync(x => x.Id == request.CustomerInstallmentId, cancellationToken);
        if(customerInstallment == null || customerInstallment.Id == 0)
            return await Result<InstallmentDto>.FailureAsync("لم يتم ايجاد العميل في التحصيل");

        var employee = await unitOfWork.Repository<Employee>().GetByIdAsync(request.EmployeeId);
        var productInstallment = await unitOfWork.Repository<ProductInstallment>().Entities
            .FirstOrDefaultAsync(x => x.CustomerInstallmentId == request.CustomerInstallmentId, cancellationToken);

        Installment? payment = new()
        {
            EntityId = Guid.CreateVersion7(),
            CustomerInstallmentId = request.CustomerInstallmentId,
            CustomerInstallmentGuid = customerInstallment.EntityId,
            PayedOn = request.PayedOn,
            Value = request.Value,
            Notes = request.Notes,
            EmployeeId = request.EmployeeId,
            EmployeeGuid = employee.EntityId,
            ProductInstallmentId = productInstallment?.Id,
            ProductInstallmentGuid = productInstallment?.EntityId,
            CreatedBy = request.CreatedBy,
            CreatedDate = DateTime.Now
        };
        //Installment? orderAdded = await unitOfWork.Repository<Installment>().AddAsync(payment);
        if(customerInstallment.Installments?.Count == 0)
        {
            customerInstallment.LastPayment = payment.PayedOn.Date;
        } else if(customerInstallment.Installments.Max(x => x.PayedOn).Date > payment.PayedOn.Date)
        {
            customerInstallment.LastPayment = customerInstallment.Installments.Max(x => x.PayedOn).Date;
        } else
        {
            customerInstallment.LastPayment = payment.PayedOn.Date;
        }
        //customerInstallment.LastPayment = customerInstallment.Installments is null ?
        //        payment.PayedOn.Date :
        //        customerInstallment.Installments.Max(x => x.PayedOn).Date > payment.PayedOn.Date ?
        //        customerInstallment.Installments.Max(x => x.PayedOn).Date : payment.PayedOn.Date;

        customerInstallment.Balance -= payment.Value;
        if(customerInstallment.Balance <= 0)
            customerInstallment.IsFinished = true;
        customerInstallment.Installments?.Add(payment);

        productInstallment?.Balance -= payment.Value;
        if(customerInstallment.Balance <= 0)
            customerInstallment.IsFinished = true;
        //productInstallment.Installments?.Add(payment);
        CustomerInstallment? updated = unitOfWork.Repository<CustomerInstallment>().Update(customerInstallment);
        if(productInstallment != null)
        {
            var productUpdated = unitOfWork.Repository<ProductInstallment>().Update(productInstallment);
        }
        if(updated == null)
            return await Result<InstallmentDto>.FailureAsync("القسط لم يضاف");

        payment.AddDomainEvent(new InstallmentPaymentCreatedEvent(payment));

        int count = await unitOfWork.Save(cancellationToken);
        return count > 0 ? await Result<InstallmentDto>.SuccessAsync((InstallmentDto)payment, $"تم اضافة قسط للعميل ")
            : await Result<InstallmentDto>.FailureAsync("فشل في اضافة القسط");
    }
}
