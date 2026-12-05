using Dream.Application.Common.Mappings;
using Dream.Application.DTOs.V1;
using Dream.Application.Interfaces.Repositories;
using Dream.Domain.V1.Entites;
using Dream.Shared;
using MediatR;

namespace Dream.Application.Features.V1.Products.Commands.Update
{
    public record ProductUpdateCommand : IRequest<Result<ProductDTO>>, IMapFrom<Product>
    {
        public Guid ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public Guid CategoryId { get; set; }
        public decimal PurchasingPrice { get; set; }
        public decimal SellingCashPrice { get; set; }
        public decimal InstallmentPrice { get; set; }
        public decimal InstallmentValue { get; set; }
        public Guid? UpdatedBy { get; set; }
    }

    internal class ItemUpdateCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<ProductUpdateCommand, Result<ProductDTO>>
    {
        public async Task<Result<ProductDTO>> Handle(ProductUpdateCommand request, CancellationToken cancellationToken)
        {
            Product product = await unitOfWork.Repository<Product>().GetByIdAsync(request.ProductId);
            if(product == null)
                return Result<ProductDTO>.Failure("لم يتم العثور على الصنف");
            product.Name = request.ProductName;
            product.ProductCategoryId = request.CategoryId;
            product.PurchasingPrice = request.PurchasingPrice;
            product.SellingCashPrice = request.SellingCashPrice;
            product.InstallmentPrice = request.InstallmentPrice;
            product.InstallmentValue = request.InstallmentValue;
            product.UpdatedBy = request.UpdatedBy;
            Product? result = await unitOfWork.Repository<Product>().UpdateAsync(product);
            result.AddDomainEvent(new ItemUpdatedEvent(product));
            int count = await unitOfWork.Save(cancellationToken);
            ProductDTO? updated = (ProductDTO)result;
            return count > 0 ? await Result<ProductDTO>.SuccessAsync(updated, $"تم تعديل الصنف {result.Name}  بنجاح") :
                await Result<ProductDTO>.FailureAsync($"فشل في تعديل الصنف {result.Name}.");
        }
    }
}
