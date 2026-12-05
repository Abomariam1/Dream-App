using Dream.Shared;
using Microsoft.Extensions.Logging;
using System.Text;
using ZamzamUiCompact.Execptions;
using ZamzamUiCompact.Models.InterFaces;
using ILogger = Microsoft.Extensions.Logging.ILogger;
using Newton = Newtonsoft.Json;

namespace ZamzamUiCompact.Services.RepositoryServices;

public class GenericService<T> : IGenericService<T> where T : IModel
{

    private readonly HttpClient _httpClient;
    private readonly ClientUser _user;
    private readonly JsonSerializerOptions option = new()
    {
        PropertyNameCaseInsensitive = true,

    };
    private readonly ILogger _logger;
    //private readonly ILogger<GenericService<T>> _logger;
    public GenericService(
        IHttpClientFactory httpClient,
        IOptionsMonitor<ClientUser> user,
        ILoggerFactory loggerFactory)
    {
        _httpClient = httpClient.CreateClient("services");
        _user = user.CurrentValue;
        _logger = loggerFactory.CreateLogger(typeof(T).Name);
    }

    public async Task<Result<T>> AddAsync(string uri, T model)
    {
        Result<T>? result = new();
        try
        {
            if(_user is null)
                throw new UserNullExecption();
            HttpResponseMessage? request = await _httpClient.PostAsJsonAsync($"{_httpClient.BaseAddress}/{uri}", model, option);
            result = await SendRequst(request);
            if(!result.Succeeded)
            {
                _logger.LogError("Post Request for {uri} failed with details {msg}", uri, result.Message);
                return result;
            }
            _logger.LogError("the Post request for {uri} succedded", uri);

            return result;

        } catch(Exception ex)
        {
            //_logger.LogCritical("exception occured {ex}", ex.Message);
            result.Exception = ex;
            result.Succeeded = false;
            _logger.LogCritical("the Post request for {uri} succedded", uri);
            return result;

        }
    }

    public async Task<Result<T>> UpdateAsync(string uri, T model)
    {
        if(_user is null)
            throw new UserNullExecption();
        HttpResponseMessage? request = await _httpClient.PutAsJsonAsync($"{_httpClient.BaseAddress}/{uri}", model, option);
        return await SendRequst(request);
    }

    public async Task<Result<int>> DeleteAsync(string uri)
    {
        if(_user is null)
            throw new UserNullExecption();
        HttpResponseMessage? request = await _httpClient.DeleteAsync($"{_httpClient.BaseAddress}/{uri}");
        if(!request.IsSuccessStatusCode)
            return new Result<int> { Succeeded = false, Message = $"fail to process" };

        Result<int>? result = await request.Content.ReadFromJsonAsync<Result<int>>();
        return result ?? new Result<int> { Succeeded = false, Message = $"fail to process" };
    }

    public async Task<Result<List<T>>> GetAllAsync(string uri)
    {
        if(_user is null)
            throw new UserNullExecption();
        Result<List<T>>? request = await _httpClient.GetFromJsonAsync<Result<List<T>>>($"{_httpClient.BaseAddress}/{uri}", option);
        return request ?? new Result<List<T>>() { Succeeded = false, Message = "faild to get the List" };
    }

    public async Task<Result<T>> GetByIdAsync(string uri)
    {
        Result<T>? request = new();
        try
        {
            if(_user is null)
                throw new UserNullExecption();
            request = await _httpClient.GetFromJsonAsync<Result<T>>($"{_httpClient.BaseAddress}/{uri}", option);
            return request ?? new Result<T>() { Succeeded = false, Message = "faild to get the Enity" };

        } catch(HttpRequestException ex)
        {
            if(ex.StatusCode == HttpStatusCode.Unauthorized)
            {
                request = new Result<T>() { Succeeded = false, Message = ex.Message };
            }
        }
        return request!;
    }

    public async Task<Result<T>> SendPostRequst(string uri, object obj)
    {
        HttpResponseMessage? response = await _httpClient
            .PostAsJsonAsync($"{_httpClient.BaseAddress}/{uri}", obj, option);
        Result<T>? result = await SendRequst(response);
        return result;
    }

    public async Task<Result<int>> PostObject(string uri, object obj)
    {
        if(_user is null)
            throw new UserNullExecption();
        HttpResponseMessage? request = await _httpClient.PostAsJsonAsync($"{_httpClient.BaseAddress}/{uri}", obj, option);
        if(!request.IsSuccessStatusCode)
        {
            return new Result<int> { Succeeded = false, Message = $"fail to process" };
        }
        Result<int>? result = await request.Content.ReadFromJsonAsync<Result<int>>();
        return result ?? new Result<int> { Succeeded = false, Message = $"fail to process" };
    }

    public async Task<Result<List<T>>?> GetListOfObject(string uri, object obj)
    {
        if(_user is null)
            throw new UserNullExecption();
        //HttpContent content = new(obj);
        //content.Headers.Add("Content-Type", "application/json");
        //content.Headers.Add("Accept", "application/json");
        string? json = JsonSerializer.Serialize(obj, option);
        var content = new StringContent(json, Encoding.UTF8, "application/json");
        HttpRequestMessage message = new()
        {
            Method = HttpMethod.Get,
            RequestUri = new Uri($"{_httpClient.BaseAddress}/{uri}"),
            Content = content,
        };
        message.Headers.Add("Accept", "application/json");
        using(HttpResponseMessage? response = await _httpClient.SendAsync(message))
        {
            if(response.IsSuccessStatusCode)
            {
                Result<List<T>>? result = await response.Content.ReadFromJsonAsync<Result<List<T>>>();
                return result;
            }
            return await Result<List<T>>.FailureAsync($"Fail to process");

        }
        //Result<List<T>>? result = await response.Content.ReadFromJsonAsync<Result<List<T>>>();
    }

    public async Task<Result<List<T>>> GetPivot(string uri)
    {
        var response = await _httpClient.GetAsync($"{_httpClient.BaseAddress}/{uri}");
        var jsonString = await response.Content.ReadAsStringAsync();
        var dataTable = Newton.JsonConvert
            .DeserializeObject<Result<List<T>>>(jsonString);

        return dataTable;

    }

    private async Task<Result<T>> SendRequst(HttpResponseMessage responseMessage)
    {
        using(HttpResponseMessage respons = responseMessage)
        {
            if(respons.StatusCode == HttpStatusCode.Unauthorized)
            {
                //_logger.LogWarning("user {user} Token's is unvalid  ", _user.CurrentValue.UserName);
                return await Result<T>.FailureAsync($"برجاء تسجيل الدخول مرة اخرى");
            }
            if(respons.StatusCode == HttpStatusCode.NotFound)
            {
                //_logger.LogWarning("request not found");
                return await Result<T>.FailureAsync($"NotFound");
            }
            if(!respons.IsSuccessStatusCode)
            {
                //_logger.LogWarning("Result for {model} did not succeeded", nameof(T));

                return await Result<T>.FailureAsync($"{responseMessage.StatusCode}");
            } else
            {
                //_logger.LogInformation("Result Succeded for {model}", nameof(T));
                return await responseMessage.Content.ReadFromJsonAsync<Result<T>>() ?? await Result<T>.FailureAsync($"محتويات فارغة");
            }
        }
    }


}
