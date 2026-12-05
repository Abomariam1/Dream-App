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
        service.AddSingleton<SeedInstallmentsService>();
    })
    .Build();
CultureInfo info = new("ar-EG");
Thread.CurrentThread.CurrentCulture = info;
Thread.CurrentThread.CurrentUICulture = info;

//string inputFilejson = @"C:\temp\csvjson.json";

//string V = @"C:\Seed\Suppliers.json";

//var jsonfile = File.ReadAllText(V);
//var options = new JsonSerializerOptions
//{
//    PropertyNameCaseInsensitive = true,
//    Converters = { new FlexibleDateTimeConverter() }
//};
//var list = JsonSerializer.Deserialize<List<SupplierModel>>(jsonfile, options);



var master = host.Services.GetRequiredService<Common>();

/********************************/
//master.AddSuppliers(list).GetAwaiter().GetResult();
master.SaleOrdersCommand().GetAwaiter().GetResult();



/********************************/
Console.WriteLine("Finished");
Console.ReadLine();

