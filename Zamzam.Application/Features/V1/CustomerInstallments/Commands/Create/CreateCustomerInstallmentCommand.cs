using Dream.Application.DTOs.V1.Sales;
using Dream.Application.Interfaces.Repositories;
using Dream.Domain.V1.Entites;
using Dream.Shared;
using MediatR;

namespace Dream.Application.Features.V1.CustomerInstallments.Commands.Create;

public record CreateCustomerInstallmentCommand(Guid CustomerId, decimal Balance, decimal InstalmentValue, Guid CreatedBy)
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
            if(customer == null || customer.CustomerId == Guid.Empty)
            {
                CustomerInstallment? newCustmer = new()
                {
                    Id = Guid.CreateVersion7(),
                    CustomerId = request.CustomerId,
                    Balance = request.Balance,
                    InstalmentValue = request.InstalmentValue,
                    CreatedBy = request.CreatedBy,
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

