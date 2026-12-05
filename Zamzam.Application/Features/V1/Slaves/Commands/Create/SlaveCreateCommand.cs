using Dream.Application.DTOs.V1;
using Dream.Application.Interfaces.Repositories;
using Dream.Domain.V1.Entites;
using Dream.Shared;
using MediatR;

namespace Dream.Application.Features.V1.Slaves.Commands.Create;

public record SlaveCreateCommand(string Name, Guid MasterId, Guid FkId) : IRequest<Result<SlaveDto>>;

internal class SlaveCreateCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<SlaveCreateCommand, Result<SlaveDto>>
{
    public async Task<Result<SlaveDto>> Handle(SlaveCreateCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var slave = new SlaveTable
            {
                Name = request.Name,
                Id = Guid.CreateVersion7(),
                MasterId = request.MasterId,
                FkId = request.FkId,
                CreatedBy = Guid.CreateVersion7(),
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
