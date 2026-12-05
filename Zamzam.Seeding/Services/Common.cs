using Dream.Application.DTOs.V1;
using Dream.Application.DTOs.V1.Customers;
using Dream.Application.DTOs.V1.Lite;
using Dream.Application.DTOs.V1.Sales;
using Dream.Application.Features.V1.Customers.Queries;
using Dream.Application.Features.V1.Employees.Queries;
using Dream.Application.Features.V1.Products.Queries.GetAllProducts;
using Dream.Application.Features.V1.Purchases.Commands.Create;
using Dream.Application.Features.V1.Sales.Commands.Create;
using Dream.Application.Features.V1.Sales.Queries;
using Dream.Application.Features.V1.Villages.Queries.GetAllVillages;
using Dream.Application.Interfaces.Repositories;
using Dream.Domain.V1.Entites;
using Dream.Domain.V1.Types;
using Dream.Shared;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Zamzam.Seeding.Converters;
using Zamzam.Seeding.Models;
using Zamzam.Seeding.Models.Orders;

namespace Dream.Seeding.Services;

public class Common(IMediator mediator, IUnitOfWork unitOfWork)
{
    public List<VillageDto> GetAllVillages()
    {
        Result<List<VillageDto>>? villages = mediator.Send(new GetAllVillagesQuery()).GetAwaiter().GetResult();
        if(villages.Succeeded)
            return villages.Data;
        return [];
    }

    public List<EmployeeLiteDto> GetEmployees()
    {
        Result<List<EmployeeLiteDto>>? employees = mediator.Send(new GetAllEmployeesLite()).GetAwaiter().GetResult();
        if(employees.Succeeded)
            return employees.Data;
        return [];
    }

    public List<ProductDTO> GetItems()
    {
        Result<List<ProductDTO>>? items = mediator.Send(new GetAllProductsQuery()).GetAwaiter().GetResult();
        if(items.Succeeded)
            return items.Data;
        return [];
    }

    public List<CustomerInstallmentDto> GetInstallmentOrders()
    {
        Result<List<CustomerInstallmentDto>>? result = mediator.Send(new GetAllInstallmentSaleOrdersQuery()).GetAwaiter().GetResult();
        return result.Data;
    }

    public List<CustomerLiteDto> GetCustomerLite()
    {
        Result<List<CustomerLiteDto>>? customerList = mediator.Send(new GetCustomerLiteList()).GetAwaiter().GetResult();
        return customerList.Succeeded ? customerList.Data : [];

    }



    //public async Task AddToMasterTable()
    //{
    //    for(int i = 21; i < 31; i++)
    //    {
    //        var master = await mediator.Send(new MasterCreateCommand($"Master {i}"));
    //    }
    //}

    //public async Task AddToSlaveTable()
    //{
    //    List<MasterTable>? masters = await unitOfWork.Repository<MasterTable>().GetAllAsync();

    //    foreach(var master in masters)
    //    {
    //        var slave = await mediator.Send(new SlaveCreateCommand($"Slave {master.Id}", master.Id));
    //    }

    //}

    public async Task GenerateGuidKey()
    {
        var table = await unitOfWork.Repository<Department>().GetAllAsync();

        table.ForEach(row =>
        {
            row.UpdatedDate = DateTime.Now;
            var result = unitOfWork.Repository<Department>().Update(row);
            Console.WriteLine(result is not null
                ? $"Row {result.Id} is updated"
                : $"Row ID {row.Id} is not saved");
        });
        var count = await unitOfWork.Save(new CancellationToken());
    }
    public async Task GenerateGuidKeyContext()
    {
        // Perform a set-based update and await it.
        //var rowsUpdated = await context.Set<Village>()
        //    .ExecuteUpdateAsync(s =>
        //    {
        //        s.SetProperty(c => c.Id, c => Guid.CreateVersion7());
        //        s.SetProperty(c => c.UpdatedDate, c => DateTime.Now);
        //    }, new CancellationToken());

        //Console.WriteLine($"{rowsUpdated} Entity rows updated");
    }

    public async Task ModifyGuidKeys()
    {
        // Perform a set-based update and await it.
        //var rowsUpdated = await context.Set<SaleOrder>()
        //    .ExecuteUpdateAsync(s => s.SetProperty(
        //        v => v.CustomerId,
        //        v => context.Set<Customer>()
        //                  .Where(c => c.Id == v.CustomerId)
        //                  .Select(g => g.Id)
        //                  .FirstOrDefault()));

        //Console.WriteLine($"{rowsUpdated} Entity rows updated");
    }

    public async Task ModifyOrderIdToCustmerInstallments()
    {
        //    var rowsUpdated = await context.Set<CustomerInstallment>()
        //            .ExecuteUpdateAsync(s => s.SetProperty(
        //v => v.OrderID,
        //v => context.Set<InstallmentedSaleOrder>()
        //            .Where(c => c.CustomerId == v.CustomerId)
        //            .Select(g => g.Id)
        //            .FirstOrDefault()));
        //    Console.WriteLine($"{rowsUpdated} Entity rows updated");
    }


    public async Task AddGovernrates(List<GovernrateModel> governrateModels)
    {
        string V = @"C:\Seed\Users.json";

        var jsonfile = await File.ReadAllTextAsync(V);
        var governrateModels2 = JsonSerializer.Deserialize<List<IdentityUser>>(jsonfile);

        foreach(var governrateModel in governrateModels)
        {
            var governrate = new Governorate
            {
                Id = governrateModel.EntityId,
                ArabicName = governrateModel.ArabicName,
                EnglishName = governrateModel.EnglishName,
                Population = governrateModel.Population,
                Area = governrateModel.Area,
                Capital = governrateModel.Capital,
                Location = governrateModel.Location,
                CreatedBy = Guid.Parse(governrateModels2.First().Id),
                CreatedDate = DateTime.Now,
            };
            await unitOfWork.Repository<Governorate>().AddAsync(governrate);
        }
        await unitOfWork.Save(new CancellationToken());
    }
    public async Task AddCities(List<CityModel> cityModels)
    {
        foreach(var cityModel in cityModels)
        {
            if(cityModel.EntityId == Guid.Empty)
                cityModel.EntityId = Guid.CreateVersion7();

            var city = new City
            {
                Id = cityModel.EntityId,
                ArabicName = cityModel.ArabicName,
                EnglishName = cityModel.EnglishName,
                Population = cityModel.Population,
                Area = cityModel.Area,
                Capital = cityModel.Capital,
                Location = cityModel.Location,
                GovernorateId = cityModel.GovernorateGuid,
            };
            await unitOfWork.Repository<City>().AddAsync(city);
        }
        await unitOfWork.Save(new CancellationToken());
    }
    public async Task AddVillages(List<VillageModel> villageModels)
    {
        string V = @"C:\Seed\Cities.json";

        var jsonfile = File.ReadAllText(V);
        //var list = JsonSerializer.Deserialize<List<GovernrateModel>>(jsonfile);
        var cities = JsonSerializer.Deserialize<List<CityModel>>(jsonfile);

        foreach(var villageModel in villageModels)
        {
            var city = cities.FirstOrDefault(c => c.Id == villageModel.CityId);
            var city2 = await unitOfWork.Repository<City>().GetByNameAsync(v => v.ArabicName == city.ArabicName);
            var village = new Village
            {
                Id = villageModel.EntityId,
                ArabicName = villageModel.ArabicName,
                EnglishName = villageModel.EnglishName,
                Population = villageModel.Population,
                Area = villageModel.Area,
                Location = villageModel.Location,
                CityId = city2.Id,
            };
            await unitOfWork.Repository<Village>().AddAsync(village);
        }
        await unitOfWork.Save(new CancellationToken());
    }
    public async Task AddCategory(List<CategoryModel> categoryModels)
    {
        foreach(var categoryModel in categoryModels)
        {
            var category = new ProductCategory
            {
                Id = categoryModel.EntityId,
                CategoryName = categoryModel.CategoryName,
                FilterType = Enum.Parse<FilterType>(categoryModel.FilterType),
            };
            await unitOfWork.Repository<ProductCategory>().AddAsync(category);
        }
        await unitOfWork.Save(new CancellationToken());
    }
    public async Task AddProducts(List<ProductModel> productModels)
    {
        foreach(var productModel in productModels)
        {
            var product = new Product
            {
                Id = productModel.EntityId,
                Name = productModel.Name,
                ProductCategoryId = productModel.ItemCategoryGuid,
                PurchasingPrice = productModel.PurchasingPrice,
                SellingCashPrice = productModel.SellingCashPrice,
                InstallmentPrice = productModel.InstallmentPrice,
                InstallmentValue = productModel.InstallmentValue,
                Balance = productModel.Balance,

            };
            await unitOfWork.Repository<Product>().AddAsync(product);
        }
        await unitOfWork.Save(new CancellationToken());
    }
    public async Task AddDepartments(List<DepartmentModel> departmentModels)
    {
        foreach(var departmentModel in departmentModels)
        {
            var department = new Department
            {
                Id = departmentModel.EntityId,
                DepName = departmentModel.DepName,
            };
            await unitOfWork.Repository<Department>().AddAsync(department);
        }
        await unitOfWork.Save(new CancellationToken());
    }
    public async Task AddEmployees(List<EmployeeModel> employeeModels)
    {
        foreach(var employeeModel in employeeModels)
        {
            var employee = new Employee
            {
                Id = employeeModel.EntityId,
                Name = employeeModel.Name,
                Phone1 = employeeModel.Phone1,
                Phone2 = employeeModel.Phone2,
                Address1 = employeeModel.Address1,
                Address2 = employeeModel.Address2,
                NationalId = employeeModel.NationalId,
                JobTitel = employeeModel.JobTitel,
                HireDate = employeeModel.HireDate,
                BirthDate = employeeModel.BirthDate,
                Salary = employeeModel.Salary,
                Qualification = employeeModel.Qualification,
                DepartmentId = employeeModel.DepartmentGuid,
                VillageId = employeeModel.VillageGuid,
            };
            await unitOfWork.Repository<Employee>().AddAsync(employee);
        }
        await unitOfWork.Save(new CancellationToken());
    }
    public async Task AddCustomers(List<CustomerModel> customerModels)
    {
        var vil = @"C:\Seed\Villages.json";
        var jsonfile = File.ReadAllText(vil);
        List<VillageModel>? list = JsonSerializer.Deserialize<List<VillageModel>>(jsonfile);


        foreach(var customerModel in customerModels)
        {

            var village = list.First(c => c.Id == customerModel.VillageId);
            var customer = new Customer
            {
                Id = customerModel.EntityId,
                Name = customerModel.Name,
                Phone1 = customerModel.Phone1,
                Phone2 = customerModel.Phone2,
                Address1 = customerModel.Address1,
                Address2 = customerModel.Address2,
                NationalCardId = customerModel.NationalCardId,
                Notes = customerModel.Notes,
                VillageId = village.EntityId,
            };
            await unitOfWork.Repository<Customer>().AddAsync(customer);
        }
        await unitOfWork.Save(new CancellationToken());
    }
    public async Task AddCollectorVillages(List<CollectorVillageModel> collectorVillageModels)
    {
        foreach(var collectorVillageModel in collectorVillageModels)
        {
            var collectorVillage = new CollectorVillage
            {
                CollectorId = collectorVillageModel.CollectorGuid,
                VillageId = collectorVillageModel.VillageGuid,
            };
            await unitOfWork.Repository<CollectorVillage>().AddAsync(collectorVillage);
        }
        await unitOfWork.Save(new CancellationToken());
    }
    public async Task AddSuppliers(List<SupplierModel> supplierModels)
    {
        foreach(var supplierModel in supplierModels)
        {
            var supplier = new Supplier
            {
                Id = supplierModel.EntityId,
                Name = supplierModel.Name,
                Phone = supplierModel.Phone,
                Address = supplierModel.Address,
                Balance = supplierModel.Balance,
            };
            await unitOfWork.Repository<Supplier>().AddAsync(supplier);
        }
        await unitOfWork.Save(new CancellationToken());
    }
    //public async Task AddRoles(List<RoleModel> roleModels)
    //{
    //    foreach(var roleModel in roleModels)
    //    {
    //        var role = new IdentityRole
    //        {
    //            Id = roleModel.EntityId.ToString(),
    //            Name = roleModel.Name,
    //            NormalizedName = roleModel.Name.ToUpper(),
    //        };
    //        await unitOfWork.Repository<IdentityRole>().AddAsync(role);
    //    }
    //    await unitOfWork.Save(new CancellationToken());
    //}

    public async Task AddPurchasesOrder()
    {
        string ordersPath = @"C:\Seed\Orders.json";
        var options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            Converters = { new FlexibleDateTimeConverter() }
        };
        var jsonfile = File.ReadAllText(ordersPath);

        var orders = JsonSerializer.Deserialize<List<OrderModel>>(jsonfile, options);
        var purchases = orders.Where(o => o.OrderType == "Purchase").ToList();

        string PurchasesPath = @"C:\Seed\PurchaseOrders.json";
        var Purchasesjsonfile = File.ReadAllText(PurchasesPath);
        var purchasesOrders = JsonSerializer.Deserialize<List<PurchasesModel>>(Purchasesjsonfile, options);

        string OrderDetailesPath = @"C:\Seed\OrderDetailes.json";
        var OrderDetailesjsonfile = File.ReadAllText(OrderDetailesPath);
        var OrderDetailes = JsonSerializer.Deserialize<List<OrderDetailsModel>>(OrderDetailesjsonfile, options);

        foreach(var purchase in purchasesOrders)
        {
            var order = orders.FirstOrDefault(p => p.Id == purchase.Id);
            var details = OrderDetailes.Where(d => d.OrderId == purchase.Id).ToList();

            var command = new PurchaseCreateCommand
            {

                SuppInvID = purchase.InvoiceNumber,
                SupplierId = purchase.SupplierGuid,
                OrderDate = order.OrderDate,
                TotalPrice = order.TotalPrice,
                TotalDiscount = order.TotalDiscount,
                TotalPayed = order.TotalPayed,
                TotalRemaining = order.TotalRemaining,
                InvoiceType = order.InvoiceType == "Cash" ? 0 : 1,
                EmployeeId = order.EmployeeGuid,
                CreatedBy = Guid.Parse("54914837-c392-4b11-b386-d883fbbae317"), // Replace with actual user ID if available
                Details = details.Select(d => new OrderDetailsDto
                {
                    ProductId = d.ItemGuid,
                    Quantity = d.Quantity,
                    Price = d.Price,
                    Discount = d.Discount,
                    Payed = d.Payed,
                    CreatedBy = Guid.Parse("54914837-c392-4b11-b386-d883fbbae317")
                }).ToList()
            };

            mediator.Send(command).GetAwaiter().GetResult();
        }


    }

    public async Task SaleOrdersCommand()
    {
        var options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            Converters = { new FlexibleDateTimeConverter() }
        };

        string ordersPath = @"C:\Seed\Orders.json";
        var jsonfile = File.ReadAllText(ordersPath);
        var orders = JsonSerializer.Deserialize<List<OrderModel>>(jsonfile, options);

        var SaleOrders = orders.Where(o => o.OrderType == "Sell").ToList();

        string OrderDetailesPath = @"C:\Seed\OrderDetailes.json";
        var OrderDetailesjsonfile = File.ReadAllText(OrderDetailesPath);
        var OrderDetailes = JsonSerializer.Deserialize<List<OrderDetailsModel>>(OrderDetailesjsonfile, options);

        string saleOrdersPath = @"C:\Seed\SaleOrders.json";
        var salejsonfile = File.ReadAllText(saleOrdersPath);
        var saleOrders = JsonSerializer.Deserialize<List<SaleOrderModel>>(salejsonfile, options);

        string InstallmentSaleOrdersPath = @"C:\Seed\InstallmentSaleOrders.json";
        var installmentSalejsonfile = File.ReadAllText(InstallmentSaleOrdersPath);
        var installmentSaleOrders = JsonSerializer.Deserialize<List<InstallmentSaleOrderModel>>(installmentSalejsonfile, options);


        foreach(var order in SaleOrders)
        {
            var order1 = saleOrders.FirstOrDefault(p => p.Id == order.Id);
            var customer = await unitOfWork.Repository<Customer>().GetByIdAsync(order1.CustomerGuid);
            var details = OrderDetailes.Where(d => d.OrderId == order.Id).ToList();
            var command = new SaleCreateCommand()
            {
                Customer = new CustomerDto
                {
                    CustomerId = customer.Id,
                    CustomerName = customer.Name,
                    Phone1 = customer.Phone1,
                    Phone2 = customer.Phone2,
                    Address1 = customer.Address1,
                    Address2 = customer.Address2,
                    NationalCardId = customer.NationalCardId,
                    Notes = customer.Notes,
                    VillageId = customer.VillageId,

                },
                EmployeeId = order.EmployeeGuid,
                OrderDate = order.OrderDate,
                TotalPrice = order.TotalPrice,
                TotalDiscount = order.TotalDiscount,
                TotalPayed = order.TotalPayed,
                TotalRemaining = order.TotalRemaining,
                InvoiceType = order.InvoiceType == "Cash" ? 0 : 1,
                SalesTeam = [],
                OrderDetails = details.Select(d => new OrderDetailsDto
                {
                    ProductId = d.ItemGuid,
                    Quantity = d.Quantity,
                    Price = d.Price,
                    Discount = d.Discount,
                    Payed = d.Payed
                }).ToList(),

            };
            if(order.InvoiceType == "Installment")
            {
                var installmentOrder = installmentSaleOrders.FirstOrDefault(p => p.Id == order.Id);
                command.InstallmentValue = installmentOrder.InstallmentValue;
                command.InstallmentPeriodInMonths = installmentOrder.InstallmentPeriodInMonths;
                command.EndOfInstallmentDate = installmentOrder.EndOfInstallmentDate;

            }
            mediator.Send(command).GetAwaiter().GetResult();
            Task.Delay(1000).Wait(); // Add a delay of 1 second between each command
        }
    }
    public async Task DeleteDb()
    {
        //await context.Database.EnsureDeletedAsync();
        //await context.Database.EnsureCreatedAsync();
    }
}