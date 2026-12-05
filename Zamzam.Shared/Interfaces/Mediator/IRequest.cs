namespace Dream.Shared.Interfaces.Mediator;

public interface IRequest<out TResponse> : IBaseRequest { }
public interface IRequest : IBaseRequest { }
