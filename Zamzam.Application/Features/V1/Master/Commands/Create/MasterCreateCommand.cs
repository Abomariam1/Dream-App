using Dream.Application.DTOs.V1;
using Dream.Application.Interfaces.Repositories;
using Dream.Domain.V1.Entites;
using Dream.Shared;
using MediatR;

namespace Dream.Application.Features.V1.Master.Commands.Create;

public record MasterCreateCommand(string MasterName, Guid CreatedBy) : IRequest<Result<MasterDto>>;

internal class MasterCreateCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<MasterCreateCommand, Result<MasterDto>>
{
    public async Task<Result<MasterDto>> Handle(MasterCreateCommand request, CancellationToken cancellationToken)
    {
        var master = new MasterTable
        {
            Name = request.MasterName,
            CreatedBy = request.CreatedBy,
            CreatedDate = DateTime.UtcNow,
        };
        MasterTable? result = await unitOfWork.Repository<MasterTable>().AddAsync(master);
        int saveResult = await unitOfWork.Save(cancellationToken);

        return saveResult > 0 ? await Result<MasterDto>.SuccessAsync((MasterDto)result) :
            await Result<MasterDto>.FailureAsync("Failed to create master record");
    }
}
