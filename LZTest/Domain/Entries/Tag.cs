using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LZTest.Domain.Entries;

[Table("Tags")]
public class Tag
{
    [Key] public int Id { get; set; }
    
    [Required]
    [MaxLength(50)]
    public string Name { get; set; }

    public virtual ICollection<Article> Articles { get; set; } = new List<Article>();
}
