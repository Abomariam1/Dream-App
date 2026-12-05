using Dream.Application.DTOs.V1;
using Dream.Application.DTOs.V1.Sales;
using Dream.Application.Features.V1.Sales.Commands.Create;
using Dream.Application.Features.V1.Sales.Queries;
using Dream.Shared;
using MediatR;
using System.Data;

namespace Dream.Seeding.Services;

public class SaleSeedService(IMediator mediator, Common common)
{
    readonly string Faileded = @"C:\temp\failded.txt";

    //public bool IsSeeded(string filePath)
    //{
    //    bool succeeded = false;
    //    object thisLock = new();
    //    List<VillageDto>? villages = common.GetAllVillages();
    //    List<SalesModelSeading>? data = ConvertJsonToList(filePath);
    //    List<EmployeeLiteDto>? employees = common.GetEmployees();
    //    List<ProductDTO>? items = common.GetItems();
    //    int[] newTeam = [];
    //    List<OrderDetailsDto>? newitems = [];
    //    if(!File.Exists(Faileded))
    //        File.WriteAllText(Faileded, "بسم الله الرحمن الرحيم\n");
    //    try
    //    {
    //        foreach(var model in data)
    //        {
    //            newTeam = Array.Empty<int>();
    //            newitems.Clear();
    //            string[]? team = model.Sellers.Length != 0 ? model.Sellers.Split('-') : [];

    //            if(team.Length > 0)
    //            {
    //                int empcount = team.Length;
    //                foreach(string empName in team)
    //                {
    //                    EmployeeLiteDto? emp = employees.FirstOrDefault(x => x.RecipientName == empName.Trim());
    //                    if(emp != null)
    //                        newTeam[empcount - 1] = emp.RecipientId;
    //                    else
    //                    {
    //                        lock(thisLock)
    //                        {
    //                            File.AppendAllText(Faileded, $"{DateTime.Now}: Faild to find employee => {empName}" +
    //                                $"  with customer => {model.CustomerName} with order date => {model.SellDate}\n");
    //                        }
    //                    }
    //                    empcount--;
    //                }
    //            }

    //            string[]? phone = model.Phone.Split('-');
    //            string phone1 = "", phone2 = "";
    //            if(phone.Length > 0 && phone.Length == 1)
    //                phone1 = phone[0];
    //            else if(phone.Length > 1)
    //                phone2 = phone[1];

    //            VillageDto? village = villages.FirstOrDefault(x => x.ArabicName.Contains(model.Village.Trim()));
    //            if(village == null)
    //            {
    //                lock(thisLock)
    //                {
    //                    File.AppendAllText(Faileded, $"{DateTime.Now}: Faild to find villag => {model.Village}" +
    //                                $"  with customer => {model.CustomerName} with order date => {model.SellDate}\n");
    //                    continue;
    //                }
    //            }

    //            EmployeeLiteDto? employee = employees.FirstOrDefault(x => x.RecipientName == model.SellsLeader.Trim());
    //            if(employee == null)
    //            {
    //                lock(thisLock)
    //                {
    //                    File.AppendAllText(Faileded, $"{DateTime.Now}: Faild Team leader => {model.SellsLeader}" +
    //                                $"  with customer => {model.CustomerName} with order date => {model.SellDate}\n");
    //                    continue;
    //                }
    //            }

    //            ProductDTO? item = items.FirstOrDefault(x => x.ProductName == model.ProductName);
    //            if(item != null)
    //            {
    //                OrderDetailsDto? odetal = new()
    //                {
    //                    ProductId = item.ProductId,
    //                    Price = model.Total,
    //                    Quantity = model.Amount,
    //                    Total = model.Total
    //                };

    //                newitems.Add(odetal);
    //            } else
    //            {
    //                lock(thisLock)
    //                {
    //                    File.AppendAllText(Faileded, $"{DateTime.Now}: Faild item => {model.ProductName}" +
    //                                $"  with customer => {model.CustomerName} with order date => {model.SellDate}\n");
    //                    continue;
    //                }
    //            }

    //            CustomerDto customer = new()
    //            {
    //                CustomerName = model.CustomerName,
    //                Phone1 = phone1,
    //                Phone2 = phone2,
    //                Address1 = model.Address,
    //                NationalCardId = model.NationalId,
    //                Notes = model.Notes,
    //                VillageId = village?.VillageId ?? 0,
    //                VillageDto = village,
    //            };

    //            var command = new SaleCreateCommand()
    //            {
    //                Customer = customer,
    //                RecipientId = employee?.RecipientId > 0 ? employee.RecipientId : 19,
    //                OrderDate = model.SellDate,
    //                TotalPrice = model.Total,
    //                TotalDiscount = 0,
    //                TotalPayed = model.Payed,
    //                TotalRemaining = model.Remaining,
    //                InvoiceType = model.InvoiceType == "كاش" ? 0 : 1,
    //                InstallmentValue = model.ProductName == "موتور وخزان" ? 350 : 150,
    //                InstallmentPeriodInMonths = 10,
    //                EndOfInstallmentDate = DateTime.Now.AddMonths(10),
    //                OrderDetails = newitems,
    //                SalesTeam = newTeam,
    //                CreatedBy = "Mostafa",
    //            };
    //            succeeded = AddOrder(command);
    //            if(!succeeded)
    //                lock(thisLock)
    //                {
    //                    File.AppendAllText(Faileded, $"{DateTime.Now}: Faild order => Customer => {model.CustomerName} - City => {model.City} - Village => {model.Village}\n");
    //                }
    //        }
    //        return succeeded;
    //    } catch(Exception ex)
    //    {
    //        Console.WriteLine(ex.Message);
    //        lock(thisLock)
    //        {
    //            File.AppendAllText(Faileded, $"Faild order => Error => {ex.Message}\n");
    //        }
    //        return succeeded;
    //    }

    //}
    public List<SalesModelSeading> ConvertJsonToList(string path)
    {
        string? content = File.ReadAllText(path);
        JsonSerializerOptions? opsions = new();
        opsions.Converters.Add(new DateTimeConverterUsingDateTimeParse());
        List<SalesModelSeading>? data = JsonSerializer.Deserialize<List<SalesModelSeading>>(content, opsions);
        return data ?? [];
    }

    public List<SalesModelSeading> ConvertCsvToList(string path)
    {
        using StreamReader? reader = new(path);
        using CsvReader data = new(reader, CultureInfo.InvariantCulture);
        if(data == null) return [];
        List<SalesModelSeading>? records = data.GetRecords<SalesModelSeading>().ToList();
        return records;
    }

    public bool AddOrder(SaleCreateCommand command)
    {
        Result<SaleResponse>? result = mediator.Send(command).GetAwaiter().GetResult();
        return result.Succeeded;
    }

    public List<SalesInstallmentsBetweenDatesDto> GetSalesInstallmentsBetweenDatesDtos(DateTime startDate, DateTime endDate)
    {
        Result<List<SalesInstallmentsBetweenDatesDto>>? result = mediator.Send(new GetInstallmentsSalesWithDatesQuery(startDate, endDate)).GetAwaiter().GetResult();
        return result.Data ?? [];
    }

    public async Task Print(List<SalesInstallmentsBetweenDatesDto> data)
    {
        //ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
        FileInfo file = new("سواقط sales.xlsx");

        await SaveExcelFile(data, file);
    }

    public void AddProductInstallment()
    {



        //var command = new ProductInstallmentAddCommand()
        //{
        //    ProductInstallmentId = customerInstallmentId,
        //    Balance = balance,
        //    PayedOn = payedOn,
        //    OrderId = orderId,
        //    ProductId = productId
        //};
        //Result<bool>? result = mediator.Send(command).GetAwaiter().GetResult();
    }

    private async Task SaveExcelFile(List<SalesInstallmentsBetweenDatesDto> delayedCustomerCollection, FileInfo file)
    {
        var dt = new DataTable();
        dt.Columns.Add("اسم العميل");
        dt.Columns.Add("التليفون");
        dt.Columns.Add("العنوان");
        dt.Columns.Add("عدد الاجهزة");
        dt.Columns.Add("اسماء الاجهزة");
        dt.Columns.Add("القرية/المدينة");
        dt.Columns.Add("تاريخ الشراء");
        dt.Columns.Add("اخر عملية دفع");
        dt.Columns.Add("الاجمالي");
        dt.Columns.Add("المدفوع");
        dt.Columns.Add("باقي");
        dt.Columns.Add("البائع");
        dt.Columns.Add("المحصل");

        foreach(var item in delayedCustomerCollection)
            dt.Rows.Add(
                item.CustomerName,
                item.Phone,
                item.Address,
                item.ProductsCount,
                item.ProductName,
                item.VillageName,
                item.SalesDate.ToShortDateString(),
                item.LastPayment.ToShortDateString(),
                (int)item.Total,
                (int)item.Payed,
                (int)item.Remainnig,
                item.DelegateName,
                item.CollectorName
                );

        //using(var package = new ExcelPackage(file))
        //{
        //    ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
        //    var worksheet = package.Workbook.Worksheets.Add($"سواقط ");
        //    worksheet.View.RightToLeft = true;
        //    worksheet.Cells["A1"].Balance = $"سواقط ";
        //    worksheet.Cells["A1:C1"].Merge = true;
        //    worksheet.Column(1).Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
        //    worksheet.Row(1).Style.Font.Size = 24;
        //    worksheet.Row(1).Style.Font.Color.SetColor(System.Drawing.Color.Blue);

        //    var rang = worksheet.Cells["A5"].LoadFromDataTable(dt, true);
        //    rang.AutoFitColumns();
        //    var tbl = worksheet.Tables.Add(rang, "delayed");
        //    tbl.Columns[5].DataStyle.NumberFormat.Format = "dd-MM-yyyy";
        //    tbl.Columns[4].DataStyle.NumberFormat.Format = "0";
        //    tbl.TableStyle = OfficeOpenXml.Table.TableStyles.Medium6;
        //    await package.SaveAsync();
        //}
    }


    public async Task AddSellOrder(SaleCreateCommand command)
    {
        Result<SaleResponse>? result = await mediator.Send(command);
    }
}

