using System.Diagnostics.CodeAnalysis;

namespace ZamzamUiCompact.ViewModels.Pages;

public partial class EmployeeViewModel(IUnitOfWork unitOfWork, IContentDialogService dialogService): BaseValidator
{
    #region Private fields
    const string employeeController = "Employee";
    const string departmentController = "Department";
    const string villagController = "Village";
    const string cityController = "City";

    //private readonly string _photoPath =
    //    $"{Directory.GetParent(path: AppDomain.CurrentDomain.BaseDirectory)!
    //        .Parent!.Parent!.Parent!.FullName}/Assets/zamzamlogo.png";
    private readonly string _photoPath2 = $"Assets/zamzamlogo.png";
    #endregion

    #region Public Properities
    [ObservableProperty]
    [Required(ErrorMessage = "يجب ادخال اسم الموظف")]
    [MaxLength(100, ErrorMessage = "الحد الاقصي للاسم 100 حرف")]
    string _employeeName = string.Empty;

    [ObservableProperty]
    [MaxLength(12)]
    string _phone1 = string.Empty;

    [ObservableProperty()]
    [MaxLength(12)]
    [AllowNull]
    string _phone2 = string.Empty;

    [Required]
    [MaxLength(150, ErrorMessage = "الحد الاقصي للعنوان 150 حرف")]
    [ObservableProperty] string _address1 = string.Empty;

    [MaxLength(150, ErrorMessage = "الحد الاقصي للعنوان 150 حرف")]
    [ObservableProperty] string _address2 = string.Empty;


    [ObservableProperty]
    [Required(ErrorMessage = "يجب ادخال الرقم القومي")]
    [RegularExpression(@"^[0-9]*$", ErrorMessage = "لايسمح بالاحرف في الرقم القومي")]
    long _nationalId;

    [Required]
    [MaxLength(30, ErrorMessage = "الحد الاقصي للمسمى الوظيفي 30 حرف")]
    [ObservableProperty] string _jobTitel = string.Empty;

    [Required]
    [DataType(DataType.Date)]
    [ObservableProperty] private DateTime _hireDate = DateTime.Today;

    [Required]
    [DataType(DataType.Date)]
    [ObservableProperty] DateTime _birthDate = DateTime.Today;

    [Required]
    //[RegularExpression(@" ^ [0 - 9] * $")]
    [ObservableProperty] decimal _salary;

    [ObservableProperty] string? _qualification = string.Empty;

    [ObservableProperty] byte[]? _photo = DefaultImag.zamzamlogo;

    [ObservableProperty] string _pathPhoto = "";
    [ObservableProperty] bool _isActive;

    [ObservableProperty] int _departmentId;

    [ObservableProperty] int _VillageId;

    [ObservableProperty]
    [Required]
    private DepartmentModel _selectedDepartment = new();

    [ObservableProperty]
    private ObservableCollection<DepartmentModel> _departments = [];

    [ObservableProperty] EmployeeModel _selectedEmployee = new();
    [ObservableProperty] ObservableCollection<EmployeeModel> _employees = [];

    [ObservableProperty]
    [Required]
    VillageModel _selectedVillage = new();


    [ObservableProperty] ObservableCollection<VillageModel> _villagesList = [];
    [ObservableProperty] ObservableCollection<VillageModel> _allVillages = [];

    [ObservableProperty] CityModel _city = new();
    [ObservableProperty] ObservableCollection<CityModel> _citesList = [];
    [ObservableProperty] ObservableCollection<CityModel> _allCities = [];

    [ObservableProperty] GovernorateModel _governorate = new();
    [ObservableProperty] ObservableCollection<GovernorateModel> _governoratesList = [];

    [ObservableProperty] bool _enabled = true;
    [ObservableProperty] Dictionary<DepartmentModel, List<EmployeeModel>> _employeesDictionary = [];
    #endregion
    #region stratup

    [RelayCommand]
    public async Task StartUp()
    {
        //Photo = DefaultImag.zamzamlogo;
        await GetAllEmployeesAsync();
        await GetGovernorates();
        var emps = Employees.GroupBy(x => x.Department)
            .Select(d => new DepartmentModel
            {
                DepartmentId = d.Key!.DepartmentId,
                DepartmentName = d.Key.DepartmentName,
                Employees = [.. d.Where(x => x.DepartmentId == d.Key.DepartmentId)]
            }).ToList();
        //Departments = new ObservableCollection<DepartmentModel>(emps);
        GetCities();
        GetVIllages();
    }
    #endregion

    #region Interface Methods
    [RelayCommand]
    public void NewEmployee()
    {
        EmployeeName = string.Empty;
        Phone1 = string.Empty;
        Phone2 = string.Empty;
        Address1 = string.Empty;
        Address2 = string.Empty;
        NationalId = 0;
        JobTitel = string.Empty;
        HireDate = DateTime.Now;
        BirthDate = DateTime.Now;
        Salary = 0;
        Qualification = string.Empty;
        Photo = DefaultImag.zamzamlogo;
        IsActive = false;
        SelectedDepartment = new();
        SelectedVillage = new();
        City = new();
        CitesList.Clear();
        VillagesList.Clear();

        Governorate = GovernoratesList[0];
    }

    [RelayCommand]
    public async Task AddAsync()
    {
        ValidateAllProperties();
        if(HasErrors)
        {
            Message = string.Join(Environment.NewLine, GetErrors().Select(e => e.ErrorMessage));
            Validate(Message, "Error", InfoBarSeverity.Error);
            return;
        }
        if(SelectedDepartment.DepartmentId == 0)
        {
            Validate("يجب ادخال القسم اولا", "Error", InfoBarSeverity.Error);
            return;
        }

        if(SelectedVillage.VillageId == 0)
        {
            Validate("يجب اختيار مدينة اولا", "Error", InfoBarSeverity.Error);
            return;
        }
        ContentDialogResult cmd = await dialogService.ShowSimpleDialogAsync(new SimpleContentDialogCreateOptions()
        {
            Content = "هل تريد اضافة موظف جديد؟",
            Title = "اضافة موظف",
            PrimaryButtonText = "نعم",
            CloseButtonText = "الغاء",
        });

        if(!cmd.HasFlag(ContentDialogResult.Primary)) return;
        EmployeeModel? newEmployee = new()
        {
            EmployeeId = 0,
            EmployeeName = EmployeeName,
            Phone1 = Phone1,
            Phone2 = Phone2,
            Address1 = Address1,
            Address2 = Address2,
            NationalId = NationalId,
            VillageId = SelectedVillage.VillageId,
            JobTitel = JobTitel,
            HireDate = HireDate,
            BirthDate = BirthDate,
            Salary = Salary,
            Qualification = Qualification,
            Photo = "",
            IsActive = IsActive,
            DepartmentId = SelectedDepartment.DepartmentId,
            Department = SelectedDepartment
        };
        Enabled = false;
        Result<EmployeeModel>? result = await unitOfWork.Service<EmployeeModel>().AddAsync(employeeController, newEmployee);
        if(result.Succeeded)
        {
            EmployeeModel? employee = result.Data;
            Employees.Add(employee);
            Validate(result.Message, "Succeeded", InfoBarSeverity.Success);
            //Message = city.Message;
        }
        else
            Validate(result.Message, "error", InfoBarSeverity.Error);

        Enabled = true;
    }

    [RelayCommand]
    public async Task UpdateAsync()
    {
        ValidateAllProperties();
        if(HasErrors)
        {
            Message = string.Join(Environment.NewLine, GetErrors().Select(e => e.ErrorMessage));
            Validate(Message, "Error", InfoBarSeverity.Error);
            return;
        }
        ContentDialogResult cmd = await dialogService.ShowSimpleDialogAsync(new SimpleContentDialogCreateOptions
        {
            Content = $"هل تريد تعديل الموظف {EmployeeName}؟",
            Title = "تعديل موظف",
            PrimaryButtonText = "نعم",
            CloseButtonText = "الغاء",
        });
        if(!cmd.HasFlag(ContentDialogResult.Primary)) return;

        if(SelectedDepartment == null) { return; }
        EmployeeModel? updatedEmployee = new()
        {
            EmployeeId = SelectedEmployee.EmployeeId,
            EmployeeName = EmployeeName,
            Phone1 = Phone1,
            Phone2 = Phone2,
            Address1 = Address1,
            Address2 = Address2,
            NationalId = NationalId,
            JobTitel = JobTitel,
            HireDate = HireDate,
            BirthDate = BirthDate,
            Salary = Salary,
            Qualification = Qualification,
            Photo = Convert.ToBase64String([]),
            IsActive = IsActive,
            DepartmentId = SelectedDepartment.DepartmentId,
            Department = SelectedDepartment,
            VillageId = SelectedVillage.VillageId,
        };
        Enabled = false;
        Result<EmployeeModel>? result = await unitOfWork.Service<EmployeeModel>().UpdateAsync(employeeController, updatedEmployee);
        if(result.Succeeded)
        {
            EmployeeModel? employee = result.Data;

            int oldEmpIndex = Employees.IndexOf(Employees.FirstOrDefault(x => x.EmployeeId == employee.EmployeeId)!);
            Employees[oldEmpIndex] = employee!;
            Validate(result.Message, "Succeeded", InfoBarSeverity.Success);
            Enabled = true;
            NewEmployee();
        }
    }

    [RelayCommand]
    public async Task DeleteAsync()
    {
        ValidateAllProperties();
        if(HasErrors)
        {
            Message = string.Join(Environment.NewLine, GetErrors().Select(e => e.ErrorMessage));
            Validate(Message, "Error", InfoBarSeverity.Error);
            return;
        }
        if(SelectedDepartment == null || SelectedEmployee.EmployeeId == 0) return;

        ContentDialogResult cmd = await dialogService.ShowSimpleDialogAsync(new SimpleContentDialogCreateOptions
        {
            Content = $"هل تريد حذف الموظف {SelectedEmployee.EmployeeName}؟",
            Title = "حذف موظف",
            PrimaryButtonText = "نعم",
            CloseButtonText = "الغاء",
        });
        if(!cmd.HasFlag(ContentDialogResult.Primary)) return;

        Enabled = false;
        Result<int>? result = await unitOfWork.Service<EmployeeModel>()
            .DeleteAsync($"{employeeController}/{SelectedEmployee.EmployeeId} ");
        if(result.Succeeded)
        {
            var index = Employees.IndexOf(SelectedEmployee);
            Employees.RemoveAt(index);
            Validate(result.Message, "Succeeded", InfoBarSeverity.Success);
        }
        Enabled = true;
    }

    [RelayCommand]
    public void AddPhoto()
    {
        OpenFileDialog openFile = new()
        {
            Title = "الصور",

            Filter = "Image Files (*.jpg;*.jpeg;*.png;*.gif;*.bmp)|*.jpg;*.jpeg;*.png;*.gif;*.bmp"
        };
        bool success = (bool)openFile.ShowDialog()!;
        if(success)
        {
            PathPhoto = openFile.FileName;
            Photo = File.ReadAllBytes(PathPhoto);
        }
    }

    private async Task GetAllEmployeesAsync()
    {
        if(Departments.Count <= 0)
        {
            Result<List<EmployeeModel>>? result = await unitOfWork.Service<EmployeeModel>().GetAllAsync($"{employeeController}/getall");
            Employees = [.. result.Data.OrderBy(x => x.EmployeeName)];
            Result<List<DepartmentModel>>? deps = await unitOfWork.Service<DepartmentModel>().GetAllAsync(departmentController);
            ObservableCollection<DepartmentModel>? depss = [.. deps.Data];
            foreach(var emp in Employees)
            {
                depss.FirstOrDefault(x => x.DepartmentId == emp.DepartmentId)!.Employees.Add(emp);
            }
            Departments = [.. depss];
        }
    }

    [RelayCommand]
    public void GetCities()
    {
        if(Governorate is null) return;
        if(Governorate.GovernorateId > 0)
        {
            var cities = AllCities
                .Where(x => x.GovernorateId == Governorate.GovernorateId);
            CitesList = new ObservableCollection<CityModel>(cities);
        }
    }

    [RelayCommand]
    public void GetVIllages()
    {
        if(City is null) return;
        if(City.CityId > 0)
        {
            var villages = AllVillages
            .Where(x => x.CityId == City.CityId);
            VillagesList = new ObservableCollection<VillageModel>(villages);
        }
    }

    private async Task GetGovernorates()
    {
        if(GovernoratesList.Count <= 0)
        {
            Result<List<GovernorateModel>>? governorates = await unitOfWork.Service<GovernorateModel>().GetAllAsync($"{cityController}/GetAlGovernorates");
            GovernoratesList = [.. governorates.Data];
            Result<List<CityModel>>? city = await unitOfWork.Service<CityModel>()
                    .GetAllAsync($"{cityController}/GetAll");
            AllCities = [.. city.Data];

            Result<List<VillageModel>>? vill = await unitOfWork.Service<VillageModel>()
                    .GetAllAsync($"{villagController}/GetAll");
            AllVillages = [.. vill.Data];
        }
    }

    [RelayCommand]
    public void FillProperities()
    {
        if(SelectedEmployee == null || string.IsNullOrEmpty(SelectedEmployee.EmployeeName)) return;

        EmployeeName = SelectedEmployee.EmployeeName;
        Phone1 = SelectedEmployee.Phone1;
        Phone2 = SelectedEmployee.Phone2;
        Address1 = SelectedEmployee.Address1;
        Address2 = SelectedEmployee.Address2;
        NationalId = SelectedEmployee.NationalId;
        JobTitel = SelectedEmployee.JobTitel;
        HireDate = SelectedEmployee.HireDate;
        BirthDate = SelectedEmployee.BirthDate;
        Salary = SelectedEmployee.Salary;
        Qualification = SelectedEmployee.Qualification ?? "";
        Photo = Convert.FromBase64String(SelectedEmployee.Photo ?? "");

        SelectedDepartment = Departments.FirstOrDefault(x => x.DepartmentId == SelectedEmployee.DepartmentId)!;
        var village = AllVillages.FirstOrDefault(x => x.VillageId == SelectedEmployee.VillageId);
        var city = AllCities.FirstOrDefault(x => x.CityId == village!.CityId)!;
        var gover = GovernoratesList.FirstOrDefault(x => x.GovernorateId == city.GovernorateId);

        var cities = AllCities
            .Where(x => x.GovernorateId == city.GovernorateId).ToList();
        CitesList = new ObservableCollection<CityModel>(cities);

        var villages = AllVillages
            .Where(x => x.CityId == city.CityId).ToList();
        VillagesList = new ObservableCollection<VillageModel>(villages);

        Governorate = gover!;
        City = city;
        SelectedVillage = village!;
    }


    #endregion

    #region Private Methods
    private static byte[] PathToPhoto(string path)
    {
        byte[] buffer = null;
        try
        {

            FileStream fs = new(path, FileMode.Open, FileAccess.Read);
            BinaryReader reader = new(fs);
            buffer = reader.ReadBytes((int)fs.Length - 1);
        }
        catch(Exception)
        {
            buffer = DefaultImag.zamzamlogo;
        }
        return buffer;

    }
    private static string ValidateBase64EncodedString(string inputText)
    {
        string stringToValidate = inputText;
        stringToValidate = stringToValidate.Replace('-', '+'); // 62nd char of encoding
        stringToValidate = stringToValidate.Replace('_', '/'); // 63rd char of encoding
        switch(stringToValidate.Length % 4) // Pad with trailing '='s
        {
            case 0: break; // No pad chars in this case
            case 2: stringToValidate += "=="; break; // Two pad chars
            case 3: stringToValidate += "="; break; // One pad char
            default:
                throw new System.Exception(
         "Illegal base64url string!");
        }

        return stringToValidate;
    }
    public byte[] ImageToByte(BitmapImage imageSource)
    {
        Stream stream = imageSource.StreamSource;
        byte[] buffer = null;
        if(stream != null && stream.Length > 0)
        {
            using(BinaryReader br = new(stream))
            {
                buffer = br.ReadBytes((Int32)stream.Length);
            }
        }

        return buffer;
    }

    #endregion
}
