using MediatR;
using Zamzam.Application.Common.Mappings;
using Zamzam.Application.DTOs.V1;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Domain.V1.Entites;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V1.Items.Commands.Update
{
    public record ItemUpdateCommand : IRequest<Result<ItemDTO>>, IMapFrom<Item>
    {
        public int ItemId { get; set; }
        public string ItemName { get; set; } = string.Empty;
        public int CategoryId { get; set; }
        public decimal PurchasingPrice { get; set; }
        public decimal SellingCashPrice { get; set; }
        public decimal InstallmentPrice { get; set; }
        public decimal InstallmentValue { get; set; }
        public string? UpdatedBy { get; set; }
    }

    internal class ItemUpdateCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<ItemUpdateCommand, Result<ItemDTO>>
    {
        public async Task<Result<ItemDTO>> Handle(ItemUpdateCommand request, CancellationToken cancellationToken)
        {
            Item item = await unitOfWork.Repository<Item>().GetByIdAsync(request.ItemId);
            if(item == null)
                return Result<ItemDTO>.Failure("لم يتم العثور على الصنف");
            item.Name = request.ItemName;
            item.ItemCategoryId = request.CategoryId;
            item.PurchasingPrice = request.PurchasingPrice;
            item.SellingCashPrice = request.SellingCashPrice;
            item.InstallmentPrice = request.InstallmentPrice;
            item.InstallmentValue = request.InstallmentValue;
            item.UpdatedBy = request.UpdatedBy;
            Item? result = await unitOfWork.Repository<Item>().UpdateAsync(item);
            result.AddDomainEvent(new ItemUpdatedEvent(item));
            int count = await unitOfWork.Save(cancellationToken);
            ItemDTO? updated = (ItemDTO)result;
            return count > 0 ? await Result<ItemDTO>.SuccessAsync(updated, $"تم تعديل الصنف {result.Name}  بنجاح") :
                await Result<ItemDTO>.FailureAsync($"فشل في تعديل الصنف {result.Name}.");
        }
    }
}
