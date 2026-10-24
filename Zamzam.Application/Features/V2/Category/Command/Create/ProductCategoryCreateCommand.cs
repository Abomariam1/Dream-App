using MediatR;
using Zamzam.Application.DTOs.V2.ProducrCategory;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Domain.V2.Entites;
using Zamzam.Domain.V2.Types;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V2.Category.Command.Create;

public class ProductCategoryCreateCommand : IRequest<Result<ProductCategoryDto>>
{
    public string CategoryName { get; set; } = string.Empty;
    public byte FilterType { get; set; }
    public Guid CreatedBy { get; internal set; } = Guid.Empty;
}

internal class ProductCategoryCreateHandler(IZamzamDb context) : IRequestHandler<ProductCategoryCreateCommand, Result<ProductCategoryDto>>
{
    public async Task<Result<ProductCategoryDto>> Handle(ProductCategoryCreateCommand request, CancellationToken cancellationToken)
    {
        var isCategoryExsit = context.ProductCategories.FirstOrDefault(x => x.CategoryName == request.CategoryName);
        if(isCategoryExsit != null || isCategoryExsit.Id != Guid.Empty)
            return await Result<ProductCategoryDto>.FailureAsync((ProductCategoryDto)isCategoryExsit, $"تم تسجيل الفئة {isCategoryExsit.CategoryName} من قبل");

        ProductCategory category = new ProductCategory
        {
            CategoryName = request.CategoryName,
            FilterType = (FilterType)request.FilterType,
            CreatedDate = DateTime.Now,
            CreatedBy = request.CreatedBy
        };
        var saved = await context.ProductCategories.AddAsync(category, cancellationToken);
        var result = saved.Entity;
        int count = await context.SaveChangesAsync(cancellationToken);

        return count > 0 ? await Result<ProductCategoryDto>.SuccessAsync((ProductCategoryDto)result) :
            await Result<ProductCategoryDto>.FailureAsync((ProductCategoryDto)isCategoryExsit, $"فشل في حفظ الفئة");
    }
}