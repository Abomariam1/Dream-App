using Dream.Application.DTOs.V1;
using Dream.Application.Interfaces.Repositories;
using Dream.Domain.V1.Entites;
using Dream.Shared;
using MediatR;

namespace Dream.Application.Features.V1.Governorates.Commands.Create;

public record GovernorateCreateCommand : IRequest<Result<GovernorateDto>>
{
    public string ArabicName { get; set; } = "";
    public string EnglishName { get; set; } = "";
    public int Population { get; set; }
    public decimal Area { get; set; }
    public string Capital { get; set; } = "";
    public string Location { get; set; } = "";
    public Guid? CreatedBy { get; set; }
}
internal class GovernorateCreateCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<GovernorateCreateCommand, Result<GovernorateDto>>
{
    public async Task<Result<GovernorateDto>> Handle(GovernorateCreateCommand request, CancellationToken cancellationToken)
    {
        var exist = await unitOfWork.Repository<Governorate>().GetByNameAsync(x => x.ArabicName == request.ArabicName);
        if(exist != null) return await Result<GovernorateDto>.FailureAsync("تم تسجيل المحافظة من قبل");
        Governorate governorate = new()
        {
            Id = Guid.CreateVersion7(),
            ArabicName = request.ArabicName,
            EnglishName = request.EnglishName,
            Population = request.Population,
            Area = request.Area,
            Capital = request.Capital,
            Location = request.Location,
            CreatedBy = request.CreatedBy
        };
        Governorate? added = await unitOfWork.Repository<Governorate>().AddAsync(governorate);
        added.AddDomainEvent(new GovernorateCreatedEvent(governorate));
        int count = await unitOfWork.Save(cancellationToken);
        GovernorateDto dto = (GovernorateDto)added;
        return count > 0 ? await Result<GovernorateDto>.SuccessAsync(dto)
            : await Result<GovernorateDto>.FailureAsync("فشل في تسجيل المحافظة, برجاء المحاولة مرة اخرى");
    }
}
