namespace LZTest.Application.Models;

public class ArticlesListResponseModel: AbstractResponseWithPagination
{
    public string? SearchQuery { get; set; }
    public List<ArticleItemModel> Articles { get; set; } = [];
}