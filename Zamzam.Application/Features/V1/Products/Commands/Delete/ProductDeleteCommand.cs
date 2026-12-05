using AutoMapper;
using Dream.Application.Interfaces.Repositories;
using Dream.Domain.V1.Entites;
using Dream.Shared;
using MediatR;

namespace Dream.Application.Features.V1.Products.Commands.Delete
{
    public record ProductDeleteCommand(Guid Id) : IRequest<Result<int>>;

    internal class ItemDeleteCommandHandler : IRequestHandler<ProductDeleteCommand, Result<int>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ItemDeleteCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<Result<int>> Handle(ProductDeleteCommand request, CancellationToken cancellationToken)
        {
            var item = await _unitOfWork.Repository<Product>().SoftDeleteAsync(request.Id);
            int count = await _unitOfWork.Save(cancellationToken);
            if(item != null)
                return Result<int>.Success(1, $"تم حذف الصنف {item.Name}");
            return Result<int>.Failure(0, "لم يتم العثور على الصنف");
        }
    }
}
