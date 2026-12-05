using Dream.Shared.Interfaces.Mediator;

namespace Dream.Shared.Mediator;

public class Sender(IServiceProvider provider) : ISender
{
    public Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default) => throw new NotImplementedException();
}
