using ZamzamUiCompact.Models.Lite;

namespace ZamzamUiCompact.Helpers;
public class AreasList(IUnitOfWork unitOfWork)
{
    const string villagController = "Village";
    const string cityController = "City";

    public async Task<List<GovernorateModel>> GetGovernoratesAsync()
    {
        Result<List<GovernorateModel>>? result = await unitOfWork.Service<GovernorateModel>()
            .GetAllAsync($"{cityController}/GetAlGovernorates");
        return result.Data;
    }

    public async Task<List<CityModel>> GetCities()
    {
        Result<List<CityModel>>? result = await unitOfWork.Service<CityModel>()
            .GetAllAsync($"{cityController}/GetAll");
        return [.. result.Data.OrderBy(x => x.ArabicName)];
    }

    public async Task<List<VillageModel>> GetVIllages()
    {
        Result<List<VillageModel>>? result = await unitOfWork.Service<VillageModel>()
            .GetAllAsync($"{villagController}/GetAll");
        return result.Data;
    }

    public async Task<List<VillageLiteModel>> GetAllLiteVillages()
    {
        var result = await unitOfWork.Service<VillageLiteModel>()
            .GetAllAsync($"{villagController}/GetAllLite");
        return [.. result.Data.OrderBy(x => x.VillageName)];
    }

}

