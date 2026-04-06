namespace LZTest.Application.Models;

public class ArticleItemModel
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Content { get; set; }
    public DateTime CreateDate { get; set; }
    public string PublishedStatus { get; set; }
    public List<string> Tags { get; set; }
}