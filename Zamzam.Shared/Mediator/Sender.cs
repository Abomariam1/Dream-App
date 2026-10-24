using Zamzam.Shared.Interfaces.Mediator;

namespace Zamzam.Shared.Mediator;

public class Sender(IServiceProvider provider) : ISender
{
    public Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default) => throw new NotImplementedException();
}
