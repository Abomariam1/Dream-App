using Dream.Application.Common.Mappings;
using Dream.Application.DTOs.V1;
using Dream.Application.Interfaces.Repositories;
using Dream.Domain.V1.Entites;
using Dream.Shared;
using MediatR;

namespace Dream.Application.Features.V1.Products.Commands.Create
{
    public record ProductCreateCommand : IRequest<Result<ProductDTO>>, IMapFrom<Product>
    {
        public string ProductName { get; set; } = string.Empty;
        public Guid CategoryId { get; set; }
        public decimal PurchasingPrice { get; set; }
        public decimal SellingCashPrice { get; set; }
        public decimal InstallmentPrice { get; set; }
        public decimal InstallmentValue { get; set; }
        public int Balance { get; set; }
        public Guid? CreatedBy { get; set; }
    }

    internal class ItemCreateCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<ProductCreateCommand, Result<ProductDTO>>
    {
        public async Task<Result<ProductDTO>> Handle(ProductCreateCommand request, CancellationToken cancellationToken)
        {
            var category = await unitOfWork.Repository<ProductCategory>().GetByIdAsync(request.CategoryId);
            Product item = new()
            {
                Id = Guid.CreateVersion7(),
                Name = request.ProductName,
                ProductCategoryId = request.CategoryId,
                PurchasingPrice = request.PurchasingPrice,
                SellingCashPrice = request.SellingCashPrice,
                InstallmentPrice = request.InstallmentPrice,
                InstallmentValue = request.InstallmentValue,
                Balance = request.Balance,
                CreatedBy = request.CreatedBy,
                CreatedDate = DateTime.Now,
            };
            var result = await unitOfWork.Repository<Product>().AddAsync(item);
            result.AddDomainEvent(new ProductCreatedEvet(item));
            var count = await unitOfWork.Save(cancellationToken);
            var resultDto = (ProductDTO)result;
            return count <= 0
                ? await Result<ProductDTO>.FailureAsync(resultDto, $"فشل في اضافة الصنف : {result.Name}")
                : await Result<ProductDTO>.SuccessAsync(resultDto, $"تم اضافة الصنف : {result.Name}");
        }
    }
}
