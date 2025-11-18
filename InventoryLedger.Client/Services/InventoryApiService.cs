using System.Net.Http.Json;
using InventoryLedger.Client.Models;

namespace InventoryLedger.Client.Services;

public class InventoryApiService
{
    private readonly HttpClient _http;

    public InventoryApiService(HttpClient http)
    {
        _http = http;
    }

    // Items
    public async Task<List<ItemDto>> GetItemsAsync(string? search = null)
    {
        var url = string.IsNullOrWhiteSpace(search) 
            ? "/api/items" 
            : $"/api/items?q={Uri.EscapeDataString(search)}";
        return await _http.GetFromJsonAsync<List<ItemDto>>(url) ?? new();
    }

    public async Task<ItemDto?> GetItemAsync(int id)
    {
        try
        {
            return await _http.GetFromJsonAsync<ItemDto>($"/api/items/{id}");
        }
        catch (HttpRequestException)
        {
            return null;
        }
    }

    public async Task<HttpResponseMessage> CreateItemAsync(ItemCreateDto item)
    {
        return await _http.PostAsJsonAsync("/api/items", item);
    }

    public async Task<HttpResponseMessage> UpdateItemAsync(int id, ItemUpdateDto item)
    {
        return await _http.PutAsJsonAsync($"/api/items/{id}", item);
    }

    public async Task<HttpResponseMessage> DeleteItemAsync(int id)
    {
        return await _http.DeleteAsync($"/api/items/{id}");
    }

    // Transactions
    public async Task<List<TransactionDto>> GetTransactionsAsync(int itemId)
    {
        return await _http.GetFromJsonAsync<List<TransactionDto>>($"/api/items/{itemId}/transactions") ?? new();
    }

    public async Task<HttpResponseMessage> CreateTransactionAsync(int itemId, TransactionCreateDto transaction)
    {
        return await _http.PostAsJsonAsync($"/api/items/{itemId}/transactions", transaction);
    }

    // Inventory Summary
    public async Task<InventorySummaryDto?> GetInventorySummaryAsync(bool lowStockOnly = false)
    {
        return await _http.GetFromJsonAsync<InventorySummaryDto>($"/api/inventory/summary?lowOnly={lowStockOnly}");
    }
}

