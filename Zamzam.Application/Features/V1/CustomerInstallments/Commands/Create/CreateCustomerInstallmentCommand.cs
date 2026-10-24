using MediatR;
using Zamzam.Application.DTOs.V1.Sales;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Domain.V1.Entites;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V1.CustomerInstallments.Commands.Create;

public record CreateCustomerInstallmentCommand(int CustomerId, decimal Balance, decimal InstalmentValue)
    : IRequest<Result<CustomerInstallmentDto>>;

internal class CreateCustomerInstallmentCommandHandler(IUnitOfWork unitOfWork)
    : IRequestHandler<CreateCustomerInstallmentCommand, Result<CustomerInstallmentDto>>
{
    public async Task<Result<CustomerInstallmentDto>> Handle(CreateCustomerInstallmentCommand request, CancellationToken cancellationToken)
    {
        CustomerInstallment? customer = await unitOfWork.Repository<CustomerInstallment>()
            .GetByNameAsync(x => x.CustomerId == request.CustomerId);
        try
        {
            if(customer == null || customer.CustomerId <= 0)
            {
                CustomerInstallment? newCustmer = new()
                {
                    EntityId = Guid.CreateVersion7(),
                    CustomerId = request.CustomerId,
                    CustomerGuid = customer != null ? customer.CustomerGuid : Guid.CreateVersion7(),
                    Balance = request.Balance,
                    InstalmentValue = request.InstalmentValue,
                    CreatedBy = "Mostafa",
                    LastPayment = DateTime.Now,
                };
                CustomerInstallment? added = await unitOfWork.Repository<CustomerInstallment>().AddAsync(newCustmer);
                int count = await unitOfWork.Save(cancellationToken);
                return count > 0 ? await Result<CustomerInstallmentDto>.SuccessAsync((CustomerInstallmentDto)added)
                    : await Result<CustomerInstallmentDto>.FailureAsync("فشل في اتمام العملية");
            } else
            {
                customer.Balance += request.Balance;
                customer.InstalmentValue += request.InstalmentValue;
                customer.LastPayment = DateTime.Now;
                CustomerInstallment? Updated = await unitOfWork.Repository<CustomerInstallment>().UpdateAsync(customer);
                int count = await unitOfWork.Save(cancellationToken);

                return count > 0 ? await Result<CustomerInstallmentDto>.SuccessAsync((CustomerInstallmentDto)Updated)
                    : await Result<CustomerInstallmentDto>.FailureAsync("فشل في اتمام العملية");
            }
        } catch(Exception ex)
        {
            return await Result<CustomerInstallmentDto>.FailureAsync(ex.Message);
        }
    }
}

