using LZTest.Domain.Enums;

namespace LZTest.Application.Models;

public class ArticleItemModel
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Content { get; set; }
    public DateTime CreateDate { get; set; }
    public PublishedStatusesEnum PublishedStatus { get; set; }
    public List<string> TagsList { get; set; } = [];
    public string? Tags => string.Join(" ", TagsList);
}