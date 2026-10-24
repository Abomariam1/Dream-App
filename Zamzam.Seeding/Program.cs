var host = Host.CreateDefaultBuilder(args)
    .ConfigureAppConfiguration(builder =>
    {
        builder.SetBasePath(Directory.GetCurrentDirectory())
        .AddJsonFile("appsettings.json", false, true);
    })
    .ConfigureServices((context, service) =>
    {
        service.AddApplicationLayer();
        service.AddEfLayer(context.Configuration);
        service.AddInfrastructureLayer();
        service.AddSingleton<Common>();
        //service.AddSingleton<SaleSeedService>();
        //service.AddSingleton<CustomerInstallmentService>();
        service.AddSingleton<SeedInstallmentsService>();
        //service.AddSingleton<MaintenanceService>();
    })
    .Build();
CultureInfo info = new("ar-EG");
Thread.CurrentThread.CurrentCulture = info;
Thread.CurrentThread.CurrentUICulture = info;

//string inputFilejson = @"C:\temp\csvjson.json";

//var maintenances = host.Services.GetRequiredService<MaintenanceService>();
//maintenances.DeleteCusts();
//CustomerInstallmentService? customerInstallment = host.Services.GetRequiredService<CustomerInstallmentService>();
//customerInstallment.updatedCustomerLastPayed();
//var done = customerInstallment.UpdateCustomerInstallmentLastPayment().GetAwaiter().GetResult();
//if(done.Succeeded)
//{
//    Console.WriteLine("Done");
//}

//installments.SeedPayments(19);

//    Console.WriteLine("خطاء");
//else
//    Console.WriteLine("Done");

//string inputFileCsv = @"C:\temp\مبيعات.csv";
var master = host.Services.GetRequiredService<Common>();

//var data = sales.GetSalesInstallmentsBetweenDatesDtos(new DateTime(2024, 8, 22), DateTime.Now);
//foreach(var installment in data)
//{
//    Console.WriteLine(installment.CustomerName);
//}
//await sales.Print(data);
//if(sales.IsSeeded(inputFilejson))
//{

//}
//var salesCsv = servic.ConvertCsvToList(inputFileCsv);
//sales.FixInstallmentDatePayment();
master.ModifyOrderIdToCustmerInstallments().GetAwaiter().GetResult();
//var guidold = Guid.NewGuid().ToString().Length;
//var guidV7 = Guid.CreateVersion7().ToString().Length;

//Console.WriteLine($"OldGuid Length      -> {guidold}");
//Console.WriteLine($"GuidV7 Length       -> {guidV7}");
//Console.WriteLine($"DateTime.Now        -> {DateTime.Now}");
//Console.WriteLine($"DateTime.UtcNow     -> {DateTime.UtcNow}");
Console.WriteLine("Finished");
Console.ReadLine();
//host.Run();

