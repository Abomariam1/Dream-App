//using Microsoft.EntityFrameworkCore;
//using Microsoft.EntityFrameworkCore.Design;
//using Microsoft.EntityFrameworkCore.Migrations;
//using Microsoft.Extensions.Configuration;
//using Zamzam.Domain.V2.Common.Interfaces;

//namespace Zamzam.EF.Context;

//public class ZamzamDbContextFactory(IDomainEventDispatcher dispatcher) : IDesignTimeDbContextFactory<ZamzamDbContext>
//{
//    public ZamzamDbContext CreateDbContext(string[] args = null)
//    {
//        //"Add-Migration Initial_ZamzamDb_Migration -Context ZamzamDbContext -OutputDir "Migrations\ZamzamDb"

//        var config = new ConfigurationBuilder()
//                            .AddJsonFile("appsettings.json")
//                            .Build();
//        var constr = config.GetConnectionString("DefaultConnection");

//        var options = new DbContextOptionsBuilder<ZamzamDbContext>();

//        options.UseSqlServer(constr,
//            b => b.MigrationsAssembly(typeof(ZamzamDbContext).Assembly.FullName));

//        //options.UseSqlServer("Data Source=.\\SQLEXPRESS;DataBase=ZamzamDb;Integrated Security=True;TrustServerCertificate=True");

//        return new ZamzamDbContext(options.Options, dispatcher);
//    }
//}
