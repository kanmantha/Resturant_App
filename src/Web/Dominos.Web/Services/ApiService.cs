// Dominos.Web - Typed HTTP clients for communicating with backend microservices
// Each service has its own HttpClient registered via AddHttpClient in Program.cs
// This keeps the API concerns separate and testable

using System.Net.Http.Json;
using System.Text;
using Dominos.Web.Models;

namespace Dominos.Web.Services;

public class ReservationApiService
{
    private readonly HttpClient _http;

    public ReservationApiService(HttpClient http) => _http = http;

    public async Task<List<ReservationViewModel>> GetAllAsync(string? search = null, int page = 1, int pageSize = 10)
    {
        var url = $"api/Reservations?page={page}&pageSize={pageSize}";
        if (!string.IsNullOrEmpty(search))
            url += $"&search={Uri.EscapeDataString(search)}";
        var result = await _http.GetFromJsonAsync<List<ReservationViewModel>>(url);
        return result ?? new List<ReservationViewModel>();
    }

    public async Task<(List<ReservationViewModel> Items, int TotalCount)> GetAllWithTotalAsync(string? search = null, int page = 1, int pageSize = 10)
    {
        var url = $"api/Reservations?page={page}&pageSize={pageSize}";
        if (!string.IsNullOrEmpty(search))
            url += $"&search={Uri.EscapeDataString(search)}";
        var response = await _http.GetAsync(url);
        response.EnsureSuccessStatusCode();
        var items = await response.Content.ReadFromJsonAsync<List<ReservationViewModel>>() ?? new();
        var totalStr = response.Headers.Contains("X-Total-Count")
            ? response.Headers.GetValues("X-Total-Count").FirstOrDefault() : null;
        int total = int.TryParse(totalStr, out var t) ? t : items.Count;
        return (items, total);
    }

    public Task<ReservationViewModel?> GetByIdAsync(int id) =>
        _http.GetFromJsonAsync<ReservationViewModel>($"api/Reservations/{id}");

    public async Task CreateAsync(ReservationViewModel reservation)
    {
        var response = await _http.PostAsJsonAsync("api/Reservations", reservation);
        response.EnsureSuccessStatusCode();
    }

    public async Task UpdateAsync(ReservationViewModel reservation)
    {
        var response = await _http.PutAsJsonAsync($"api/Reservations/{reservation.Id}", reservation);
        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteAsync(int id)
    {
        var response = await _http.DeleteAsync($"api/Reservations/{id}");
        response.EnsureSuccessStatusCode();
    }
}

public class MenuApiService
{
    private readonly HttpClient _http;

    public MenuApiService(HttpClient http) => _http = http;

    public async Task<List<MenuItemViewModel>> GetAllAsync(string? category = null, string? search = null)
    {
        var url = "api/Menu";
        var queryParams = new List<string>();
        if (!string.IsNullOrEmpty(category))
            queryParams.Add($"category={Uri.EscapeDataString(category)}");
        if (!string.IsNullOrEmpty(search))
            queryParams.Add($"search={Uri.EscapeDataString(search)}");
        if (queryParams.Any())
            url += "?" + string.Join("&", queryParams);
        var result = await _http.GetFromJsonAsync<List<MenuItemViewModel>>(url);
        return result ?? new List<MenuItemViewModel>();
    }

    public Task<MenuItemViewModel?> GetByIdAsync(int id) =>
        _http.GetFromJsonAsync<MenuItemViewModel>($"api/Menu/{id}");

    public async Task CreateAsync(MenuItemViewModel item)
    {
        var response = await _http.PostAsJsonAsync("api/Menu", item);
        response.EnsureSuccessStatusCode();
    }

    public async Task UpdateAsync(MenuItemViewModel item)
    {
        var response = await _http.PutAsJsonAsync($"api/Menu/{item.Id}", item);
        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteAsync(int id)
    {
        var response = await _http.DeleteAsync($"api/Menu/{id}");
        response.EnsureSuccessStatusCode();
    }
}

public class OrderApiService
{
    private readonly HttpClient _http;

    public OrderApiService(HttpClient http) => _http = http;

    public async Task<List<OrderViewModel>> GetAllAsync(string? search = null, int page = 1, int pageSize = 10)
    {
        var url = $"api/Orders?page={page}&pageSize={pageSize}";
        if (!string.IsNullOrEmpty(search))
            url += $"&search={Uri.EscapeDataString(search)}";
        var result = await _http.GetFromJsonAsync<List<OrderViewModel>>(url);
        return result ?? new List<OrderViewModel>();
    }

    public async Task<(List<OrderViewModel> Items, int TotalCount)> GetAllWithTotalAsync(string? search = null, int page = 1, int pageSize = 10)
    {
        var url = $"api/Orders?page={page}&pageSize={pageSize}";
        if (!string.IsNullOrEmpty(search))
            url += $"&search={Uri.EscapeDataString(search)}";
        var response = await _http.GetAsync(url);
        response.EnsureSuccessStatusCode();
        var items = await response.Content.ReadFromJsonAsync<List<OrderViewModel>>() ?? new();
        var totalStr = response.Headers.Contains("X-Total-Count")
            ? response.Headers.GetValues("X-Total-Count").FirstOrDefault() : null;
        int total = int.TryParse(totalStr, out var t) ? t : items.Count;
        return (items, total);
    }

    public Task<OrderViewModel?> GetByIdAsync(int id) =>
        _http.GetFromJsonAsync<OrderViewModel>($"api/Orders/{id}");

    public async Task CreateAsync(OrderViewModel order)
    {
        var response = await _http.PostAsJsonAsync("api/Orders", order);
        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new HttpRequestException($"API returned {(int)response.StatusCode}: {error}");
        }
    }

    public async Task UpdateStatusAsync(int id, string status)
    {
        var content = new StringContent($"\"{status}\"", Encoding.UTF8, "application/json");
        var response = await _http.PutAsync($"api/Orders/{id}/status", content);
        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteAsync(int id)
    {
        var response = await _http.DeleteAsync($"api/Orders/{id}");
        response.EnsureSuccessStatusCode();
    }
}

public class TakeoutApiService
{
    private readonly HttpClient _http;

    public TakeoutApiService(HttpClient http) => _http = http;

    public async Task<List<TakeoutViewModel>> GetAllAsync(string? search = null, int page = 1, int pageSize = 10)
    {
        var url = $"api/TakeoutOrders?page={page}&pageSize={pageSize}";
        if (!string.IsNullOrEmpty(search))
            url += $"&search={Uri.EscapeDataString(search)}";
        var result = await _http.GetFromJsonAsync<List<TakeoutViewModel>>(url);
        return result ?? new List<TakeoutViewModel>();
    }

    public async Task<(List<TakeoutViewModel> Items, int TotalCount)> GetAllWithTotalAsync(string? search = null, int page = 1, int pageSize = 10)
    {
        var url = $"api/TakeoutOrders?page={page}&pageSize={pageSize}";
        if (!string.IsNullOrEmpty(search))
            url += $"&search={Uri.EscapeDataString(search)}";
        var response = await _http.GetAsync(url);
        response.EnsureSuccessStatusCode();
        var items = await response.Content.ReadFromJsonAsync<List<TakeoutViewModel>>() ?? new();
        var totalStr = response.Headers.Contains("X-Total-Count")
            ? response.Headers.GetValues("X-Total-Count").FirstOrDefault() : null;
        int total = int.TryParse(totalStr, out var t) ? t : items.Count;
        return (items, total);
    }

    public Task<TakeoutViewModel?> GetByIdAsync(int id) =>
        _http.GetFromJsonAsync<TakeoutViewModel>($"api/TakeoutOrders/{id}");

    public async Task CreateAsync(TakeoutViewModel order)
    {
        var response = await _http.PostAsJsonAsync("api/TakeoutOrders", order);
        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            throw new HttpRequestException($"API returned {(int)response.StatusCode}: {error}");
        }
    }

    public async Task UpdateStatusAsync(int id, string status)
    {
        var content = new StringContent($"\"{status}\"", Encoding.UTF8, "application/json");
        var response = await _http.PutAsync($"api/TakeoutOrders/{id}/status", content);
        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteAsync(int id)
    {
        var response = await _http.DeleteAsync($"api/TakeoutOrders/{id}");
        response.EnsureSuccessStatusCode();
    }
}
