using Dream.Application.DTOs.V1.Maintenances;
using Dream.Application.Interfaces.Repositories;
using Dream.Domain.V1.Entites;
using Dream.Domain.V1.Types;
using Dream.Shared;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Dream.Application.Features.V1.Maintainences.Queries.Print;

public record PrintToMaintenanceQuery(List<Guid> Villages) : IRequest<Result<List<PrintMaintenanceDto>>>;

internal class PrintToMaintenanceQueryHandler(IUnitOfWork unitOfWork) :
    IRequestHandler<PrintToMaintenanceQuery, Result<List<PrintMaintenanceDto>>>
{
    public async Task<Result<List<PrintMaintenanceDto>>> Handle(PrintToMaintenanceQuery request, CancellationToken cancellationToken)
    {
        List<PrintMaintenanceDto>? result = [];
        bool isAll = request.Villages.Count == 0;
        if(isAll)
        {
            result = [.. unitOfWork.Repository<Maintenance>().Entities
           .Include(x => x.Customer)
           .ThenInclude(x => x!.Village)
           .Include(x => x.CustomerMaintenances)
           .OrderBy(x => x.CustomerId)
           .SelectMany(x => x.CustomerMaintenances!.Where(c => c.NextDate.Date <= DateTime.Now.Date)
           , (main, cust) => new
           {
               main.CustomerId,
               CustomerName = main.Customer != null ? main.Customer.Name : string.Empty,
               Phone = main.Customer != null ? main.Customer.Phone1 : string.Empty,
               Address = main.Customer != null ? main.Customer.Address1 : string.Empty,
               Village = main.Customer != null ? main.Customer.Village != null ? main.Customer.Village.ArabicName : string.Empty : string.Empty,
               Candle = ConvertEnumToString(cust.CandelType),
           })
           .GroupBy(x => new
           {
               x.CustomerId,
               x.CustomerName,
               x.Phone,
               x.Address,
               x.Village,
           })
           .Select(x => new PrintMaintenanceDto
           {
               CustomerName = x.Key.CustomerName,
               Phone = x.Key.Phone!,
               Address = x.Key.Address!,
               Village = x.Key.Village,
               Candles = string.Concat(x.Select(c => c.Candle + " - ")),
           })];
        } else
        {
            foreach(Guid vilage in request.Villages)
            {
                List<PrintMaintenanceDto>? result2 = [.. unitOfWork.Repository<Maintenance>().Entities
               .Include(x => x.Customer)
               .ThenInclude(x => x!.Village)
               .Include(x => x.CustomerMaintenances)
               .Where(x => x.Customer != null && x.Customer.VillageId == vilage)
               .OrderBy(x => x.CustomerId)
               .SelectMany(x => x.CustomerMaintenances != null ? x.CustomerMaintenances.Where(c => c.NextDate.Date <= DateTime.Now.Date) : Enumerable.Empty<CustomerMaintenance>(),
               (main, cust) => new
               {
                   main.CustomerId,
                   CustomerName = main.Customer != null ? main.Customer.Name : string.Empty,
                   Phone = main.Customer != null ? main.Customer.Phone1 : string.Empty,
                   Address = main.Customer != null ? main.Customer.Address1 : string.Empty,
                   Village = main.Customer != null ? main.Customer.Village != null ? main.Customer.Village.ArabicName : string.Empty : string.Empty,
                   Candle = ConvertEnumToString(cust.CandelType),
               })
               .GroupBy(x => new
               {
                   x.CustomerId,
                   x.CustomerName,
                   x.Phone,
                   x.Address,
                   x.Village,
               })
               .Select(x => new PrintMaintenanceDto
               {
                   CustomerName = x.Key.CustomerName,
                   Phone = x.Key.Phone!,
                   Address = x.Key.Address!,
                   Village = x.Key.Village,
                   Candles = string.Concat(x.Select(c => c.Candle + " - ")),
               })];
                result.AddRange(result2);
            }
        }

        return await Result<List<PrintMaintenanceDto>>.SuccessAsync(result);
    }

    private static string ConvertEnumToString(CandleType candle)
    {
        string cnd = "";
        switch(candle)
        {
            case CandleType.FirstStage:
                cnd = "مرحلة اولى";
                break;
            case CandleType.SecondStage:
                cnd = "مرحلة ثانية";
                break;
            case CandleType.ThirdStage:
                cnd = "مرحلة ثالثة";
                break;
            case CandleType.FourthStage:
                cnd = "مرحلة رابعة";
                break;
            case CandleType.FifthStage:
                cnd = "مرحلة خامسة";
                break;
            case CandleType.SixthStage:
                cnd = "مرحلة سادسة";
                break;
            case CandleType.SeventhStage:
                cnd = "مرحلة سابعة";
                break;
        }
        return cnd;
    }
}

