using MediatR;
using Zamzam.Application.Common.Mappings;
using Zamzam.Application.DTOs.V1;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Domain.V1.Entites;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V1.Items.Commands.Create
{
    public record ItemCreateCommand : IRequest<Result<ItemDTO>>, IMapFrom<Item>
    {
        public string ItemName { get; set; } = string.Empty;
        public int CategoryId { get; set; }
        public decimal PurchasingPrice { get; set; }
        public decimal SellingCashPrice { get; set; }
        public decimal InstallmentPrice { get; set; }
        public decimal InstallmentValue { get; set; }
        public int Balance { get; set; }
        public string? CreatedBy { get; set; }
    }

    internal class ItemCreateCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<ItemCreateCommand, Result<ItemDTO>>
    {
        public async Task<Result<ItemDTO>> Handle(ItemCreateCommand request, CancellationToken cancellationToken)
        {
            var category = await unitOfWork.Repository<ItemCategory>().GetByIdAsync(request.CategoryId);
            Item item = new()
            {
                EntityId = Guid.CreateVersion7(),
                Name = request.ItemName,
                ItemCategoryId = request.CategoryId,
                ItemCategoryGuid = category.EntityId,
                PurchasingPrice = request.PurchasingPrice,
                SellingCashPrice = request.SellingCashPrice,
                InstallmentPrice = request.InstallmentPrice,
                InstallmentValue = request.InstallmentValue,
                Balance = request.Balance,
                CreatedBy = request.CreatedBy,
                CreatedDate = DateTime.Now,
            };
            var result = await unitOfWork.Repository<Item>().AddAsync(item);
            result.AddDomainEvent(new ItemCreatedEvet(item));
            var count = await unitOfWork.Save(cancellationToken);
            var resultDto = (ItemDTO)result;
            return count <= 0
                ? await Result<ItemDTO>.FailureAsync(resultDto, $"فشل في اضافة الصنف : {result.Name}")
                : await Result<ItemDTO>.SuccessAsync(resultDto, $"تم اضافة الصنف : {result.Name}");
        }
    }
}
