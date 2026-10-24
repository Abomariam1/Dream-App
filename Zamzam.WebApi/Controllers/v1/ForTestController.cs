using MediatR;
using Microsoft.AspNetCore.Authorization;

namespace Zamzam.WebApi.Controllers.v1;

[Authorize]
public class ForTestController(IMediator mediator): ApiControllerBase
{

}
