using MediatR;
using Zamzam.Application.DTOs.V1;
using Zamzam.Application.Interfaces.Repositories;
using Zamzam.Domain.V1.Entites;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V1.Slaves.Commands.Create;

public record SlaveCreateCommand(string Name, Guid MasterId, int FkId) : IRequest<Result<SlaveDto>>;

internal class SlaveCreateCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<SlaveCreateCommand, Result<SlaveDto>>
{
    public async Task<Result<SlaveDto>> Handle(SlaveCreateCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var slave = new SlaveTable
            {
                Name = request.Name,
                EntityId = Guid.CreateVersion7(),
                MasterId = request.MasterId,
                FkId = request.FkId,
                CreatedBy = "Mostafa",
                CreatedDate = DateTime.UtcNow,
            };
            var reslt = await unitOfWork.Repository<SlaveTable>().AddAsync(slave);
            var saveResult = await unitOfWork.Save(cancellationToken);
            return saveResult > 0 ? await Result<SlaveDto>.SuccessAsync((SlaveDto)slave) :
                await Result<SlaveDto>.FailureAsync("Not Saved");
        } catch(Exception ex)
        {
            return await Task.FromResult(Result<SlaveDto>.Failure(ex.Message));
        }
    }
}
