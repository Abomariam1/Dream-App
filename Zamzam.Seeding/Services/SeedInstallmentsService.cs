using Dream.Application.DTOs.V1.Customers;
using Dream.Application.Features.V1.InstallmentPayment.Commands.Create;
using Dream.Application.Interfaces.Repositories;
using Dream.Domain.V1.Entites;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Dream.Seeding.Services;

public class SeedInstallmentsService(IMediator mediator, IUnitOfWork unitOfWork, Common common)
{
    readonly string Faileded = @"C:\temp\failded.txt";
    readonly string notFound = @"C:\temp\NotFound.txt";
    readonly string MoreThanOne = @"C:\temp\MoreThanOne.txt";
    private object toLock = new();

    // 1- get Custmers from database
    public List<CustomerLiteDto> Customers => common.GetCustomerLite();

    // 2- Map Customer Csv file to InstallmentMappingJson class
    public List<InstallmentMappingJson> InstallmentMappings => ConvertJsonToList(@"C:\temp\csvjson.json");

    // - 3 loop of installment mapping

    // 3- fill Customer name in installment 

    // 3- check if customer in installment exist on database customer

    // 4- Update Customer Balance in CustomerInstallments in 

    public void SeedPayments(Guid employeeId)
    {
        int count = InstallmentMappings.Max(x => x.InstallmentId);
        for(int i = 1; i <= count; i++)
        {
            List<InstallmentMappingJson>? instalments = InstallmentMappings.Where(x => x.InstallmentId == i).ToList();

            InstallmentMappingJson? named = instalments.FirstOrDefault(x => !string.IsNullOrEmpty(x.InstallmentName));
            if(named != null)
            {
                IEnumerable<CustomerLiteDto>? matched = Customers.Where(x => x.CustomerName == named.InstallmentName);


                switch(matched.Count())
                {
                    case 0:
                        AddNotFoundCustmer($"{named.InstallmentId} - {named.InstallmentName}", employeeId, notFound);
                        break;

                    case 1:
                        CustomerInstallment? customerinstallment = unitOfWork.Repository<CustomerInstallment>()
                            .GetByNameAsync(x => x.CustomerId == matched.First().CustomerId)
                            .GetAwaiter().GetResult();
                        foreach(var instalment in instalments)
                        {

                            if(!string.IsNullOrEmpty(instalment.InstallmentName)) continue;
                            instalment.InstallmentName = named.InstallmentName;
                            InstallmentPaymentCreateCommand command = new()
                            {
                                ProductInstallmentId = customerinstallment.Id,
                                PayedOn = instalment.InstallmentDate,
                                Value = instalment.Payed,
                                Notes = instalment.Notes ?? "",
                                EmployeeId = employeeId,
                                CreatedBy = Guid.Parse("00000000-0000-0000-0000-000000000001")
                            };
                            var sent = mediator.Send(command).GetAwaiter().GetResult();
                            if(sent.Succeeded)
                                Console.WriteLine("Done");
                            else
                            {
                                AddFaildCustmer(instalment, Faileded);
                                Console.WriteLine("Failed");
                            }
                        }
                        break;

                    case > 1:
                        AddFoundMultiNamedCustmer(matched, employeeId, MoreThanOne);
                        break;

                    default:
                        break;
                }
            }
        }
    }


    public Guid GetCustumerId(InstallmentMappingJson customer)
    {
        if(customer is null) return Guid.Empty;
        CustomerLiteDto? cust = Customers.FirstOrDefault(x => x.CustomerName == customer.InstallmentName);
        return cust is not null ? cust.CustomerId : Guid.Empty;
    }


    public List<InstallmentMappingJson> ConvertJsonToList(string path)
    {
        string? content = File.ReadAllText(path);
        JsonSerializerOptions? opsions = new();
        opsions.Converters.Add(new DateTimeConverterUsingDateTimeParse());
        List<InstallmentMappingJson>? data = JsonSerializer.Deserialize<List<InstallmentMappingJson>>(content, opsions);
        return data ?? [];
    }


    public void AddNotFoundCustmer(string name, Guid employeeId, string path)
    {
        lock(toLock)
        {
            string? content = $"Customer {name} Not Found at employee {employeeId}\n";
            if(!File.Exists(path))
            {
                File.WriteAllText(path, "بسم الله الرحمن الرحيم\n");

                File.AppendAllText(path, content);
            } else
            {
                File.AppendAllText(path, content);
            }
        }
    }

    public void AddFaildCustmer(InstallmentMappingJson installment, string path)
    {
        lock(toLock)
        {
            string? content = $"Customer {installment.InstallmentName} Faild\n";
            if(!File.Exists(path))
            {
                File.WriteAllText(path, "بسم الله الرحمن الرحيم\n");

                File.AppendAllText(path, content);
            } else
            {
                File.AppendAllText(path, content);
            }
        }
    }

    public void AddFoundMultiNamedCustmer(IEnumerable<CustomerLiteDto> installments, Guid employeeId, string path)
    {
        lock(toLock)
        {
            if(!File.Exists(path))
                File.WriteAllText(Faileded, "بسم الله الرحمن الرحيم\n");
            foreach(var installment in installments)
            {
                string content = $"More than custmer {installment.CustomerId} - {installment.CustomerName} at employee {employeeId} \n";
                File.AppendAllText(Faileded, content);
            }
        }
    }

    public void FixInstallmentDatePayment()
    {
        var payed = unitOfWork.Repository<CustomerInstallment>().Entities
            .Include(x => x.ProductInstallments)
            .Where(x => x.ProductInstallments != null && x.ProductInstallments.Count > 0 && x.Balance > 0);
        foreach(var cust in payed)
        {
            if(cust.LastPayment < cust.ProductInstallments.Max(x => x.PayedOn))
            {
                cust.LastPayment = cust.ProductInstallments.Max(x => x.PayedOn);
                unitOfWork.Repository<CustomerInstallment>().Update(cust);
            }
        }
        int count = unitOfWork.Save(CancellationToken.None).GetAwaiter().GetResult();
        Console.WriteLine($"Updated {count} Installments");
    }
}

