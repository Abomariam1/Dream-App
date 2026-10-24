using MediatR;
using Microsoft.AspNetCore.Identity;
using Zamzam.Application.Security;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V1.Members.Commands.Create;
public record RegisterUserRolesCommand(string UserName, List<string> Roles): IRequest<Result<string>>;

public class RegisterUserRolesCommandHandler(UserManager<ApplicationUser> _userManager, RoleManager<IdentityRole> roleManager)
    : IRequestHandler<RegisterUserRolesCommand, Result<string>>
{
    public async Task<Result<string>> Handle(RegisterUserRolesCommand request, CancellationToken cancellationToken)
    {
        var user = await _userManager.FindByNameAsync(request.UserName);
        if(user is null)
        {
            return Result<string>.Failure($"User {request.UserName} not found");
        }

        foreach(var role in request.Roles)
        {
            if(!await roleManager.RoleExistsAsync(role))
            {
                return Result<string>.Failure($"Role {role} not found");
            }
        }

        IList<string>? _oldUserRoles = await _userManager.GetRolesAsync(user);

        if(_oldUserRoles.Count != 0)
        {
            await _userManager.RemoveFromRolesAsync(user, _oldUserRoles);
        }

        await _userManager.AddToRolesAsync(user, request.Roles);
        return Result<string>.Success("Roles added successfully");

    }
}
