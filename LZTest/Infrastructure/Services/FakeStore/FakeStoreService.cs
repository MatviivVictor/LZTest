using LZTest.Application.Interfaces;
using LZTest.Infrastructure.Services.FakeStore.Models;

namespace LZTest.Infrastructure.Services.FakeStore;

public class FakeStoreService: IFakeStoreService
{
    private readonly HttpClient _httpClient;

    public FakeStoreService(IHttpClientFactory clientFactory)
    {
        _httpClient = clientFactory.CreateClient("FakeStoreClient");
    }

    public async Task<List<FakeStoreProduct>> GetProducts()
    {
        var url = "products";
        var response = await _httpClient.GetAsync(url);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<List<FakeStoreProduct>>() ?? [];
    }
}