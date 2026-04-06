namespace LZTest.Application.Models;

public class ArticlesListResponseModel: AbstractResponseWithPagimation
{
    public string? SearchQuery { get; set; }
    public List<ArticleItemModel> Articles { get; set; } = [];
}