using Microsoft.AspNetCore.Components;
using MudBlazor;
using Newtonsoft.Json;
using OnlineShop.Shared.Modules.Common;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace OnlineShop.Shared.Services.Common;

public class HttpClientHelper
{
    private readonly HttpClient _httpClient;
    private readonly ISnackbar _snackbar;
    private readonly NavigationManager _navigationManager;

    public HttpClientHelper(HttpClient httpClient, ISnackbar snackbar, NavigationManager navigationManager)
    {
        _httpClient = httpClient;
        _snackbar = snackbar;
        _navigationManager = navigationManager;
    }

    //Query
    private string CreateQuery(string api, Dictionary<string, string>? queryParams)
    {
        var queryBuilder = new StringBuilder(api);
        if (queryParams is not null && queryParams.Count > 0)
        {
            queryBuilder.Append(api.Contains('?') ? '&' : '?');
            queryBuilder.Append(string.Join('&',
                queryParams
                    .Where(kvp => !string.IsNullOrWhiteSpace(kvp.Key))
                    .Select(kvp => $"{Uri.EscapeDataString(kvp.Key)}={Uri.EscapeDataString(kvp.Value)}")));
        }
        return queryBuilder.ToString();
    }

    //GET – List
    public async Task<PagedResult<TEntity>> GetList<TEntity>(string api, int page, int pageSize,
        Dictionary<string, string>? queryParams = null, CancellationToken ct = default)
    {
        try
        {
            queryParams ??= new();
            queryParams["page"] = $"{page}";
            queryParams["pageSize"] = $"{pageSize}";

            var url = CreateQuery(api, queryParams);
            var response = await _httpClient.GetAsync(url, ct);

            if (!response.IsSuccessStatusCode)
            {
                _snackbar.Add($"Error fetching data: {response.StatusCode}", Severity.Error);
                return new();
            }

            var json = await response.Content.ReadAsStringAsync(ct);
            return JsonConvert.DeserializeObject<PagedResult<TEntity>>(json) ?? new();
        }
        catch (Exception ex)
        {
            _snackbar.Add($"An error occurred while fetching list: {ex.Message}", Severity.Error);
            return new();
        }
    }


    public async Task<TEntity?> Get<TEntity>(string api,
    Dictionary<string, string>? queryParams = null,
    CancellationToken ct = default)
    {
        try
        {
            var url = CreateQuery(api, queryParams);
            var response = await _httpClient.GetAsync(url, ct);

            if (!response.IsSuccessStatusCode)
            {
                HandleError(response);
                return default;
            }

            var json = await response.Content.ReadAsStringAsync(ct);
            return JsonConvert.DeserializeObject<TEntity>(json);
        }
        catch (Exception ex)
        {
            _snackbar.Add($"Error during GET: {ex.Message}", Severity.Error);
            return default;
        }
    }

    //GET – Single
    public async Task<TEntity?> GetSingle<TEntity>(string api, Dictionary<string, string>? queryParams = null,
        CancellationToken ct = default)
    {
        try
        {
            var url = CreateQuery(api, queryParams);
            var response = await _httpClient.GetAsync(url, ct);

            if (!response.IsSuccessStatusCode)
            {
                if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                    _navigationManager.NavigateTo("/login");

                _snackbar.Add($"Error fetching item: {response.StatusCode}", Severity.Error);
                return default;
            }

            var json = await response.Content.ReadAsStringAsync(ct);
            return JsonConvert.DeserializeObject<TEntity>(json);
        }
        catch (Exception ex)
        {
            _snackbar.Add($"An error occurred while fetching item: {ex.Message}", Severity.Error);
            return default;
        }
    }

    //POST (With output)
    public async Task<TResult?> Post<TResult>(string api, object? body = null, CancellationToken ct = default)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync(api, body, ct);

            if (!response.IsSuccessStatusCode)
            {
                HandleError(response);
                return default;
            }

            var result = await response.Content.ReadFromJsonAsync<TResult>(cancellationToken: ct);
            _snackbar.Add("Operation completed successfully", Severity.Success);
            return result;
        }
        catch (Exception ex)
        {
            _snackbar.Add($"An error occurred while posting: {ex.Message}", Severity.Error);
            return default;
        }
    }

    //POST (Without output)
    public async Task<bool> Post(string api, object? body = null, CancellationToken ct = default)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync(api, body, ct);
            if (!response.IsSuccessStatusCode)
            {
                HandleError(response);
                return false;
            }

            _snackbar.Add("Saved successfully", Severity.Success);
            return true;
        }
        catch (Exception ex)
        {
            _snackbar.Add($"Error during POST: {ex.Message}", Severity.Error);
            return false;
        }
    }

    //PUT
    public async Task<bool> Put(string api, object body, CancellationToken ct = default)
    {
        try
        {
            var response = await _httpClient.PutAsJsonAsync(api, body, ct);
            if (!response.IsSuccessStatusCode)
            {
                HandleError(response);
                return false;
            }

            _snackbar.Add("Updated successfully", Severity.Success);
            return true;
        }
        catch (Exception ex)
        {
            _snackbar.Add($"Error during PUT: {ex.Message}", Severity.Error);
            return false;
        }
    }

    //DELETE
    public async Task<bool> Delete(string api, CancellationToken ct = default)
    {
        try
        {
            var response = await _httpClient.DeleteAsync(api, ct);
            if (!response.IsSuccessStatusCode)
            {
                HandleError(response);
                return false;
            }

            _snackbar.Add("Deleted successfully", Severity.Success);
            return true;
        }
        catch (Exception ex)
        {
            _snackbar.Add($"Error during DELETE: {ex.Message}", Severity.Error);
            return false;
        }
    }

    //General error handling
    private async void HandleError(HttpResponseMessage response)
    {
        if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
        {
            _snackbar.Add("Unauthorized - please login again", Severity.Error);
            _navigationManager.NavigateTo("/login");
            return;
        }

        string msg = $"HTTP {(int)response.StatusCode}: {response.ReasonPhrase}";
        try
        {
            var err = await response.Content.ReadAsStringAsync();
            if (!string.IsNullOrWhiteSpace(err)) msg += $" | {err}";
        }
        catch { }

        _snackbar.Add(msg, Severity.Error);
    }
}
