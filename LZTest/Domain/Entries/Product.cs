using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LZTest.Domain.Entries;

[Table("Products")]
public class Product
{
    [Key] public int Id { get; set; }
    public int FakeStoreId { get; set; }
    public string? Title { get; set; }
    public decimal Price { get; set; }
    public string? Description { get; set; }
    public string? Category { get; set; }
    public string? Image { get; set; }
}