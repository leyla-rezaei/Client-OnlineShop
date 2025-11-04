using Microsoft.AspNetCore.Components;
using MudBlazor;
using Newtonsoft.Json;
using OnlineShop.Shared.Modules;
using OnlineShop.Shared.Modules.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShop.Shared.Services;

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


    private string CreateQuery(string api, Dictionary<string, string>? queryParams)
    {
        var queryBuilder = new StringBuilder(api);

        if (queryParams is not null && queryParams.Count > 0)
        {
            queryBuilder.Append(api.Contains('?') ? '&' : '?');

            bool first = true;
            foreach (var kvp in queryParams)
            {
                if (!string.IsNullOrWhiteSpace(kvp.Key) && kvp.Value is not null)
                {
                    if (!first)
                        queryBuilder.Append('&');
                    queryBuilder.Append($"{Uri.EscapeDataString(kvp.Key)}={Uri.EscapeDataString(kvp.Value)}");
                    first = false;
                }
            }
        }


        return queryBuilder.ToString();
    }

    public async Task<PagedResult<TEntity>> GetList<TEntity>(string api, int page, int pageSize,
            Dictionary<string, string>? queryParams = null)
    {
        try
        {
            //var queryBuilder = new StringBuilder($"{api}?PageNumber={page}&PageSize={pageSize}");

            //if (queryParams is not null && queryParams.Count > 0)
            //{
            //    foreach (var kvp in queryParams)
            //    {
            //        if (!string.IsNullOrWhiteSpace(kvp.Key) && kvp.Value is not null)
            //        {
            //            queryBuilder.Append($"&{Uri.EscapeDataString(kvp.Key)}={Uri.EscapeDataString(kvp.Value)}");
            //        }
            //    }
            //}
            if (queryParams is null) queryParams = new();

            queryParams.Add("PageNumber", $"{page}");
            queryParams.Add("PageSize", $"{pageSize}");

            var url = CreateQuery(api, queryParams);

            var response = await _httpClient.GetAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                _snackbar.Add($"Error:");
                return new();

            }

            var contentResponse = await response.Content.ReadAsStringAsync();
            var result = JsonConvert.DeserializeObject<PagedResult<TEntity>>(contentResponse);

            return result;
        }
        catch (Exception ex)
        {
            _snackbar.Add($"An error occurred while fetching the list: {ex.Message}", Severity.Error);
            return new();
        }
    }

    public async Task<TEntity?> GetSingle<TEntity>(string api, Dictionary<string, string>? queryParams = null)
    {
        try
        {
            var url = CreateQuery(api, queryParams);

            var response = await _httpClient.GetAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                _snackbar.Add($"Error:");
                return default;

            }

            var contentResponse = await response.Content.ReadAsStringAsync();
            var result = JsonConvert.DeserializeObject<TEntity>(contentResponse);

            if (result == null)
            {
                _snackbar.Add("Failed to deserialize response data", Severity.Error);
                return default;
            }



            return result;
        }
        catch (Exception ex)
        {
            _snackbar.Add($"An error occurred while fetching the single item: {ex.Message}", Severity.Error);
            return default; // Return default value for TEntity
        }
    }

    //public async Task<TEntity> PostPut<TEntity, TInput>(string api, TInput input, long id) where TEntity : BaseEntity, new()
    //{
    //    try
    //    {
    //        HttpResponseMessage response;
    //        if (id == 0)
    //        {
    //            response = await _httpClient.PostAsJsonAsync(api, input);
    //        }
    //        else
    //        {
    //            response = await _httpClient.PutAsJsonAsync($"{api}/{id}", input);
    //        }

    //        response.EnsureSuccessStatusCode();

    //        var result = await response.Content.ReadFromJsonAsync<SingleResponse<TEntity>>();

    //        if (result == null)
    //        {
    //            _snackbar.Add("Failed to deserialize response data", Severity.Error);
    //            return default; // Return default value for TEntity
    //        }

    //        if (result.Status != ResponseStatus.Success)
    //        {
    //            _snackbar.Add($"Error: {result.Status}.{result.Message}", Severity.Error);
    //            return default; // Return default value for TEntity
    //        }

    //        if (id > 0)
    //            _snackbar.Add("Item updated successfully", Severity.Success);
    //        else
    //            _snackbar.Add("Item added successfully", Severity.Success);

    //        return result.Result;
    //    }
    //    catch (Exception ex)
    //    {
    //        _snackbar.Add($"An error occurred: {ex.Message}", Severity.Error);
    //        return default; // Return default value for TEntity
    //    }
    //}

    //public async Task<JustResponse> PostPut<TInput>(string api, TInput input, bool isPost = true)
    //{
    //    try
    //    {
    //        HttpResponseMessage response;
    //        if (isPost)
    //        {
    //            response = await _httpClient.PostAsJsonAsync(api, input);
    //        }
    //        else
    //        {
    //            response = await _httpClient.PutAsJsonAsync(api, input);
    //        }

    //        response.EnsureSuccessStatusCode();

    //        var result = await response.Content.ReadFromJsonAsync<JustResponse>();

    //        if (result == null)
    //        {
    //            _snackbar.Add("Failed to deserialize response data", Severity.Error);
    //            return null;
    //        }

    //        if (result.Status != ResponseStatus.Success)
    //        {
    //            _snackbar.Add($"Error: {result.Status}. {result.Message}", Severity.Error);
    //            return null;
    //        }

    //        if (isPost)
    //            _snackbar.Add("Item added successfully", Severity.Success);
    //        else
    //            _snackbar.Add("Item updated successfully", Severity.Success);

    //        return result;
    //    }
    //    catch (Exception ex)
    //    {
    //        _snackbar.Add($"An error occurred: {ex.Message}", Severity.Error);
    //        return null;
    //    }
    //}

    //public async Task Delete(string api)
    //{
    //    try
    //    {
    //        var response = await _httpClient.DeleteAsync(api);

    //        if (!response.IsSuccessStatusCode)
    //        {
    //            var content = await response.Content.ReadFromJsonAsync<ApiError>();

    //            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
    //            {
    //                _snackbar.Add("Unauthorized");
    //                _navigationManager.NavigateTo("/login");
    //            }
    //            else
    //            {
    //                _snackbar.Add($"Failed to delete item: {content.Message}", Severity.Error);
    //            }
    //            return;
    //        }

    //        _snackbar.Add("Item Deleted successfully", Severity.Success);
    //    }
    //    catch (Exception ex)
    //    {
    //        _snackbar.Add($"An error occurred while deleting the item: {ex.Message}", Severity.Error);
    //    }
    //}    

}
