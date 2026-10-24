using MediatR;
using Zamzam.Application.DTOs.V1.Sales;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Domain.V1.Entites;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V1.Sales.Commands.Create;

public record ProductInstallmentAddCommand(List<ProductInstallmentDto> ProductInstallments) : IRequest<Result<bool>>;
internal class ProductInstallmentAddCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<ProductInstallmentAddCommand, Result<bool>>
{
    public async Task<Result<bool>> Handle(ProductInstallmentAddCommand request, CancellationToken cancellationToken)
    {
        var productInstallments = new List<ProductInstallment>();


        foreach(var productInstallmentDto in request.ProductInstallments)
        {
            var customerInstallment = await unitOfWork.Repository<CustomerInstallment>().GetByIdAsync(productInstallmentDto.CustomerInstallmentId);

            var productInstallment = new ProductInstallment
            {
                CustomerInstallmentId = productInstallmentDto.CustomerInstallmentId,
                ProductId = productInstallmentDto.ProductId,
                InstalmentValue = productInstallmentDto.InstalmentValue,
                Balance = productInstallmentDto.Balance,
                PayedOn = productInstallmentDto.PayedOn,
                OrderId = productInstallmentDto.OrderId
            };
            productInstallments.Add(productInstallment);
        }

        await unitOfWork.Repository<ProductInstallment>().AddRangAsync(productInstallments);
        int count = await unitOfWork.Save(cancellationToken);
        return count > 0 ? await Result<bool>.SuccessAsync(true) : new Result<bool>();
    }
}
