using MediatR;
using Zamzam.Application.DTOs.V1;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Domain.V1.Entites;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V1.Master.Commands.Create;

public record MasterCreateCommand(string MasterName) : IRequest<Result<MasterDto>>;

internal class MasterCreateCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<MasterCreateCommand, Result<MasterDto>>
{
    public async Task<Result<MasterDto>> Handle(MasterCreateCommand request, CancellationToken cancellationToken)
    {
        var master = new MasterTable
        {
            EntityId = Guid.CreateVersion7(),
            Name = request.MasterName,
            CreatedBy = "System",
            CreatedDate = DateTime.UtcNow,
        };
        MasterTable? result = await unitOfWork.Repository<MasterTable>().AddAsync(master);
        int saveResult = await unitOfWork.Save(cancellationToken);

        return saveResult > 0 ? await Result<MasterDto>.SuccessAsync((MasterDto)result) :
            await Result<MasterDto>.FailureAsync("Failed to create master record");
    }
}
