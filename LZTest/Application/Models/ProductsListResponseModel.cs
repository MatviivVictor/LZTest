namespace LZTest.Application.Models;

public class ProductsListResponseModel : AbstractResponseWithPagination
{
    public string? SearchQuery { get; set; }
    public List<ProductItemModel> Products { get; set; } = [];   
}