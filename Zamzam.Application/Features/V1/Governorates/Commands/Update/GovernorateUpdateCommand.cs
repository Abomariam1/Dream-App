using MediatR;
using Zamzam.Application.DTOs.V1;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Domain.V1.Entites;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V1.Governorates.Commands.Update;

public record GovernorateUpdateCommand : IRequest<Result<GovernorateDto>>
{
    public int GovernorateId { get; set; }
    public string ArabicName { get; set; } = "";
    public string EnglishName { get; set; } = "";
    public int Population { get; set; }
    public decimal Area { get; set; }
    public string Capital { get; set; } = "";
    public string Location { get; set; } = "";
    public string? UpdatedBy { get; set; } = "";
}

internal class GovernorateUpdateCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<GovernorateUpdateCommand, Result<GovernorateDto>>
{
    public async Task<Result<GovernorateDto>> Handle(GovernorateUpdateCommand request, CancellationToken cancellationToken)
    {
        var exist = await unitOfWork.Repository<Governorate>().GetByNameAsync(x => x.ArabicName == request.ArabicName);
        if(exist == null) return await Result<GovernorateDto>.FailureAsync("لم يتم ايجاد المحافظة...");
        Governorate governorate = new()
        {
            Id = request.GovernorateId,
            ArabicName = request.ArabicName,
            EnglishName = request.EnglishName,
            Population = request.Population,
            Area = request.Area,
            Capital = request.Capital,
            Location = request.Location,
            UpdatedBy = request.UpdatedBy,
        };
        Governorate? updated = await unitOfWork.Repository<Governorate>().UpdateAsync(governorate);
        updated.AddDomainEvent(new GovernorateUpdatedEvent(governorate));
        int count = await unitOfWork.Save(cancellationToken);
        GovernorateDto dto = (GovernorateDto)updated;
        return count > 0 ? await Result<GovernorateDto>.SuccessAsync(dto)
            : await Result<GovernorateDto>.FailureAsync("فشل في تعديل المحافظة, برجاء المحاولة مرة اخرى");

    }
}
