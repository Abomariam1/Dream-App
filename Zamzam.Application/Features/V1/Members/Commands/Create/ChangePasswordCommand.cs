using MediatR;
using Microsoft.AspNetCore.Identity;
using Zamzam.Application.Security;
using Zamzam.Shared;

namespace Zamzam.Application.Features.V1.Members.Commands.Create;
public record ChangePasswordCommand(string UserName, string OldPassword, string NewPassword, string ConfirmNewPassword): IRequest<Result<int>>;

internal class ChangePasswordCommandHandler(UserManager<ApplicationUser> _userManager): IRequestHandler<ChangePasswordCommand, Result<int>>
{
    public async Task<Result<int>> Handle(ChangePasswordCommand request, CancellationToken cancellationToken)
    {
        {
            ApplicationUser? user = await _userManager.FindByNameAsync(request.UserName);
            if(user is null)
            {
                return await Result<int>.FailureAsync("فشل في تغيير كلمة المرور");
            }


            if(request.NewPassword == request.ConfirmNewPassword)
            {
                var result = await _userManager.ChangePasswordAsync(user, request.OldPassword, request.NewPassword);

                if(!result.Succeeded)
                    return await Result<int>.FailureAsync(string.Join(Environment.NewLine, result.Errors.Select(e => e.Description)));

            }
            var updated = await _userManager.UpdateAsync(user);
            updated = await _userManager.UpdateSecurityStampAsync(user);

            return await Result<int>.SuccessAsync($"تم تغيير كلمة المرور بنجاح للمستخدم {user.UserName}....");
        }
    }
}