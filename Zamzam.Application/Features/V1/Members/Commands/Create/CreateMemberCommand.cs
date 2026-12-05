using Dream.Application.Security;
using Dream.Shared;
using MediatR;
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace Dream.Application.Features.V1.Members.Commands.Create;

public record CreateMemberCommand : IRequest<Result<int>>
{
    public required string UserName { get; set; }
    public required string Password { get; set; }
    [Compare(nameof(Password))]
    public required string ConfirmPassword { get; set; }
    public string? Email { get; set; }
    public required string Permission { get; set; }

}

internal class CreateMemberCommandHandler(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager) : IRequestHandler<CreateMemberCommand, Result<int>>
{

    public async Task<Result<int>> Handle(CreateMemberCommand request, CancellationToken cancellationToken)
    {
        ApplicationUser user = new()
        {
            UserName = request.UserName,
            Email = request.Email,
        };
        string permission = request.Permission;

        if(!string.IsNullOrEmpty(permission))
            await roleManager.GetRoleNameAsync(new IdentityRole(permission));
        else
            return await Result<int>.FailureAsync("برجاء ادخال الصلاحية");


        if(await userManager.FindByNameAsync(user.UserName) != null)
        {
            return await Result<int>.FailureAsync("هذا الاسم مستخدم من قبل, برجاء استخدام اسم اخر...");
        }

        IdentityResult? result = await userManager.CreateAsync(user, request.Password);
        IdentityResult? role = await userManager.AddToRoleAsync(user, permission);
        if(!role.Succeeded)
        {
            return await Result<int>.FailureAsync(string.Join(Environment.NewLine, role.Errors.Select(e => e.Description)));
        }

        if(result.Succeeded)
        {
            return await Result<int>.SuccessAsync($"تم تسجيل المستخدم {user.UserName} بنجاح....");
        }
        return await Result<int>.FailureAsync(string.Join(Environment.NewLine, result.Errors.Select(e => e.Description)));


    }
}
