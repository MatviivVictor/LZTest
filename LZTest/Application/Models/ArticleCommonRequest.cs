using LZTest.Domain.Enums;

namespace LZTest.Application.Models;

public class ArticleCommonRequest
{
    public string Title { get; set; }
    public string Content { get; set; }
    public DateTime CreateDate { get; set; }
    public PublishedStatusesEnum PublishedStatus { get; set; }
    public string Tags { get; set; }
}