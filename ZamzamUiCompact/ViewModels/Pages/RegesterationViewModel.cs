using System.Diagnostics.CodeAnalysis;
using System.Text.RegularExpressions;

namespace ZamzamUiCompact.ViewModels.Pages;
public partial class RegesterationViewModel(IUnitOfWork unitOfWork,
    IContentDialogService dialogService,
    ISnackbarService snackbar): BaseValidator
{
    private const string accountController = "Account";
    public event EventHandler? FormAddedCompleted;
    public event EventHandler? FormAddedFailed;

    [ObservableProperty]
    [Required]
    [MaxLength(30)]
    [CustomValidation(typeof(RegesterationViewModel), nameof(ValidateUserName))]
    string _userName = string.Empty;

    [ObservableProperty]
    [Required]
    [MaxLength(30)]
    string _password1 = string.Empty;

    [ObservableProperty]
    string _confirmPassword1 = string.Empty;

    [ObservableProperty]
    [EmailAddress]
    [AllowNull]
    string _email = string.Empty;
    private static readonly Dictionary<string, string> permissions = new()
    {
        { "مدير عام", "admin" },
        {"مدير موارد بشرية", "hr"},
        {"مدير مالي", "finance"},
        {"مدير الحاسب الالي" , "IT"},
        {"مدير مشتريات", "purchasing"},
        {"موظف مشتريات", "purchasing"},
        {"مدير مبيعات", "sales"},
        {"مندوب مبيعات", "salesEmp"},
        {"مدير تسويق", "marketing"},
        {"موظف تسويق", "marketing"},
        {"مدير مخازن", "store"},
        {"مدير صيانة", "maintenance"},
        {"موظف دعم فني", "support"},
    };
    [ObservableProperty]
    List<string> _permissions = [.. permissions.Keys];



    [ObservableProperty]
    [Required]
    [MaxLength(30)]
    [CustomValidation(typeof(RegesterationViewModel), nameof(ValidatePermission))]
    string _permission;

    [ObservableProperty]
    UserModel _user = new();


    [ObservableProperty]
    ObservableCollection<RegesterationViewModel> _users;

    [RelayCommand]
    public async Task AddUser()
    {
        ValidateAllProperties();
        if(HasErrors)
        {
            Message = string.Join(Environment.NewLine, GetErrors().Select(e => e.ErrorMessage));
            FormAddedFailed?.Invoke(this, EventArgs.Empty);
            //Validate(Message, "Error", InfoBarSeverity.Error);
            return;
        }
        if(Password1 != ConfirmPassword1)
        {
            Validate("كلمة المرور غير متطابقة", "Error", InfoBarSeverity.Error);
        }
        ContentDialogResult cmd = await dialogService.ShowSimpleDialogAsync(new SimpleContentDialogCreateOptions()
        {
            Content = "هل تريد اضافة مستخدم جديد؟",
            Title = "اضافة مستخدم",
            PrimaryButtonText = "نعم",
            CloseButtonText = "الغاء",
        });
        if(!cmd.HasFlag(ContentDialogResult.Primary)) return;

        User = new()
        {
            UserName = UserName,
            Password = Password1,
            ConfirmPassword = ConfirmPassword1,
            Email = Email,
            Permission = permissions[Permission],
        };

        Result<int>? result = await unitOfWork.Service<UserModel>()
            .PostObject($"{accountController}/register", User);
        if(result.Succeeded)
            snackbar.Show("اضافة مستخدم",
                $"تم انشاء المستخدم {User.UserName} بنجاح... ",
                ControlAppearance.Info,
                new SymbolIcon(SymbolRegular.Info24),
                TimeSpan.FromSeconds(5));
        else
        {
            snackbar.Show("خطأ",
                "حدث خطاء ما! برجاء حاول مرة اخرى",
                ControlAppearance.Info,
                new SymbolIcon(SymbolRegular.ErrorCircle24),
                TimeSpan.FromSeconds(5));
        }

    }

    public static ValidationResult ValidateUserName(string userName, ValidationContext context)
    {
        _ = (RegesterationViewModel)context.ObjectInstance ?? throw new ArgumentNullException(nameof(context.ObjectInstance));

        if(string.IsNullOrEmpty(userName))
            return new ValidationResult("اسم المستخدم مطلوب");

        bool isValid = RegexValidation().IsMatch(userName);
        if(!isValid)
            return new ValidationResult("اسم المستخدم يجب ان يحتوي على حروف او ارقام فقط");

        if(userName.Length < 3)
            return new ValidationResult("اسم المستخدم يجب ان يكون اكبر من 3 حروف");
        if(userName.Length > 30)
            return new ValidationResult("اسم المستخدم يجب ان يكون اقل من 30 حرف");

        return ValidationResult.Success!; // Use the null-forgiving operator to suppress the warning.  
    }

    [GeneratedRegex(@"^[a-zA-Z0-9]+$")]
    private static partial Regex RegexValidation();
    public static ValidationResult ValidatePermission(string permission, ValidationContext context)
    {
        _ = (RegesterationViewModel)context.ObjectInstance ?? throw new ArgumentNullException(nameof(context.ObjectInstance));
        if(string.IsNullOrEmpty(permission))
            return new ValidationResult("الصلاحية مطلوبة");
        if(!permissions.ContainsKey(permission))
            return new ValidationResult("الصلاحية غير صحيحة");
        return ValidationResult.Success!; // Use the null-forgiving operator to suppress the warning.
    }
}

