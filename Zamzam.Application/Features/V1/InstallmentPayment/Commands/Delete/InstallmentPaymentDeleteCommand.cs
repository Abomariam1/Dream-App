using Dream.Application.Interfaces.Repositories;
using Dream.Domain.V1.Entites;
using Dream.Shared;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Dream.Application.Features.V1.InstallmentPayment.Commands.Delete;

public record InstallmentPaymentDeleteCommand(Guid InstalmentId) : IRequest<Result<int>>;
internal class InstallmentPaymentDeleteCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<InstallmentPaymentDeleteCommand, Result<int>>
{
    public async Task<Result<int>> Handle(InstallmentPaymentDeleteCommand request, CancellationToken cancellationToken)
    {
        Installment? installment = await unitOfWork.Repository<Installment>().GetByIdAsync(request.InstalmentId);
        if(installment is null) return await Result<int>.FailureAsync("لم يتم العثور على القسط");


        ProductInstallment? productInstallment = await unitOfWork.Repository<ProductInstallment>()
            .GetByNameAsync(x => x.Id == installment.ProductInstallmentId);

        CustomerInstallment? customerInstallment = await unitOfWork.Repository<CustomerInstallment>().Entities
            .Include(x => x.ProductInstallments)
            .ThenInclude(x => x.Installments)
            .FirstOrDefaultAsync(x => x.Id == productInstallment.CustomerInstallmentId, cancellationToken);

        var saleOrder = new InstallmentedSaleOrder() { OrderDetails = [] };
        try
        {
            saleOrder = await unitOfWork.Repository<InstallmentedSaleOrder>().Entities
                .FirstAsync(x => x.Id == productInstallment!.OrderId, cancellationToken: cancellationToken);
        } catch(Exception)
        {
            return await Result<int>.FailureAsync("لم يتم العثور على القسط");
        }



        var installments = customerInstallment.ProductInstallments?.Select(x => x.Installments).FirstOrDefault()?.Where(x => x.Id != installment.Id).ToList();
        installments?.RemoveAll(x => x.Id == installment.Id);

        customerInstallment.Balance += installment.Value;
        if(customerInstallment.Balance > 0 && customerInstallment.IsFinished)
            customerInstallment.IsFinished = false;
        //customerInstallment.Installments.Remove(deleted);
        var lastPayed = installments != null && installments.Count > 0 ? installments.Max(x => x.PayedOn) : saleOrder.OrderDate;
        customerInstallment.LastPayment = lastPayed;

        var deleted = await unitOfWork.Repository<Installment>().HardDeleteAsync(request.InstalmentId);
        deleted.AddDomainEvent(new InstallmentPaymentDeletedEvent(deleted));

        _ = await unitOfWork.Repository<CustomerInstallment>().UpdateAsync(customerInstallment);

        if(productInstallment is not null && productInstallment.Id != Guid.Empty)
        {
            productInstallment.Balance += installment.Value;
            productInstallment.PayedOn = lastPayed;
            var updatedProductInstallment = await unitOfWork.Repository<ProductInstallment>().UpdateAsync(productInstallment);
        }


        int count = await unitOfWork.Save(cancellationToken);
        return count > 0 ? await Result<int>.SuccessAsync(count)
            : await Result<int>.FailureAsync("فشل في حذف القسط");
    }
}

