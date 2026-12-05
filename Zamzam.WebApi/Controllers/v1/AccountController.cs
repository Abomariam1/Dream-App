using Dream.Application.Features.V1.LogIn.Commands;
using Dream.Application.Features.V1.Members.Commands.Create;
using Dream.Application.Security;
using Dream.Shared;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Dream.WebApi.Controllers.v1;

public class AccountController(IMediator mediator,
    ILogger<AccountController> logger,
    UserManager<ApplicationUser> userManager,
    RoleManager<IdentityRole> roleManager) : ApiControllerBase
{
    //create Account new user

    [HttpPost("register")]
    public async Task<Result<int>> Regestration(CreateMemberCommand command)
    {
        var result = await mediator.Send(command);
        return result;
    }

    [HttpPost("login")]
    public async Task<ActionResult<Result<AuthResult>>> Login(LogInMemberCommand command)
    {
        if(!ModelState.IsValid)
        {
            logger.LogError("Error: User {user} can not login", command.UserName);
            return await Result<AuthResult>.FailureAsync("ادخل اسم المسنخدم وكلمة المرور!!!");
        }
        return await mediator.Send(command);

    }

    [HttpPost("refreshToken")]
    public async Task<ActionResult<Result<AuthResult>>> RefreshTokenAsync(RefreshTokenCreateCommand command)
    {
        if(!ModelState.IsValid)
            return await Result<AuthResult>.FailureAsync($"the request is {ModelState.ValidationState}");

        return await mediator.Send(command);
    }

    [Authorize]
    [HttpGet("getuser")]
    public Result<ActionResult> GetUser() => Result<ActionResult>.Success(Ok());

    //[Authorize]
    [HttpPost("addRole")]
    public async Task<Result<string>> AddRole(string roleName)
    {
        if(!ModelState.IsValid)
            return Result<string>.Failure("فشل في اضافة الصلاحية");
        if(await roleManager.RoleExistsAsync(roleName))
        {
            return Result<string>.Failure("الصلاحية موجودة مسبقاً");
        }
        IdentityRole role = new(roleName)
        {
            ConcurrencyStamp = Guid.CreateVersion7().ToString(),

        };
        IdentityResult result = await roleManager.CreateAsync(role);
        if(!result.Succeeded)
        {
            return Result<string>.Failure(string.Join(Environment.NewLine, result.Errors
                .Select(e => e.Description)));
        }
        return Result<string>.Success($"تم اضافة الصلاحية {roleName} بنجاح");
    }

    [Authorize]
    [HttpPost("changePassword")]
    public async Task<Result<int>> ChangePassword(ChangePasswordCommand command)
    {
        if(!ModelState.IsValid)
            return Result<int>.Failure("فشل في تغيير كلمة المرور");
        return await mediator.Send(command);
    }

    [Authorize]
    [HttpPost("addUserRole")]
    public async Task<Result<string>> AddUserRoles(RegisterUserRolesCommand command)
    {
        if(!ModelState.IsValid)
            return await Result<string>.FailureAsync("فشل في تغيير كلمة المرور");
        return await mediator.Send(command);
    }

    [HttpGet("test")]
    public async Task<Result<string>> Test()
    {
        return await Result<string>.SuccessAsync("Test");
    }
}
