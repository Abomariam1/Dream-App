using MediatR;
using Microsoft.AspNetCore.Authorization;

namespace Dream.WebApi.Controllers.v1;

[Authorize]
public class ForTestController(IMediator mediator): ApiControllerBase
{

}
