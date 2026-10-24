using MediatR;
using Microsoft.EntityFrameworkCore;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Domain.V1.Entites;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V1.InstallmentPayment.Commands.Delete;

public record InstallmentPaymentDeleteCommand(int InstalmentId) : IRequest<Result<int>>;
internal class InstallmentPaymentDeleteCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<InstallmentPaymentDeleteCommand, Result<int>>
{
    public async Task<Result<int>> Handle(InstallmentPaymentDeleteCommand request, CancellationToken cancellationToken)
    {
        Installment? installment = await unitOfWork.Repository<Installment>().GetByIdAsync(request.InstalmentId);
        if(installment is null) return await Result<int>.FailureAsync("لم يتم العثور على القسط");


        CustomerInstallment? customerInstallment = await unitOfWork.Repository<CustomerInstallment>().Entities
            .Include(x => x.Installments)
            .FirstOrDefaultAsync(x => x.Id == installment.CustomerInstallmentId, cancellationToken: cancellationToken);

        var productInstallment = await unitOfWork.Repository<ProductInstallment>()
            .GetByNameAsync(x => x.Id == installment.ProductInstallmentId);

        var saleOrder = new InstallmentedSaleOrder() { OrderDetails = [] };
        try
        {
            saleOrder = await unitOfWork.Repository<InstallmentedSaleOrder>().Entities
                .FirstAsync(x => x.EntityId == customerInstallment!.OrderID, cancellationToken: cancellationToken);
        } catch(Exception)
        {
            return await Result<int>.FailureAsync("لم يتم العثور على القسط");
        }



        var installments = customerInstallment.Installments?.Where(x => x.Id != installment.Id).ToList();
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

        if(productInstallment is not null && productInstallment.Id > 0)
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

