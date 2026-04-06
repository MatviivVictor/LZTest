using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using LZTest.Domain.Enums;

namespace LZTest.Domain.Entries;

[Table("Articles")]
public class Article
{
    [Key] public int Id { get; set; }
    public string Title { get; set; }
    public string Content { get; set; }
    public DateTime CreateDate { get; set; } = DateTime.UtcNow;
    public PublishedStatusesEnum PublishedStatus { get; set; } = PublishedStatusesEnum.NotPublished;
    public virtual ICollection<Tag> Tags { get; set; } = new List<Tag>();

    [NotMapped]
    public string Tag => string.Join(", ", Tags.Select(t => t.Name));
}