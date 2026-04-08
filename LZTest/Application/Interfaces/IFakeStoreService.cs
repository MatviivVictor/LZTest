using LZTest.Infrastructure.Services.FakeStore.Models;

namespace LZTest.Application.Interfaces;

public interface IFakeStoreService
{
    Task<List<FakeStoreProduct>> GetProducts();
}