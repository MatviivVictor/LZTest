using System.ComponentModel.DataAnnotations;
using LZTest.Domain.Enums;

namespace LZTest.Application.Models;

public class ArticleCommonRequest
{
    [Required]
    [MaxLength(50)]
    public string Title { get; set; }
    [Required]
    public string Content { get; set; }
    // [PastDate]
    public DateTime CreateDate { get; set; }
    public PublishedStatusesEnum PublishedStatus { get; set; }
    public string? Tags { get; set; }
}

// public class PastDateAttribute : ValidationAttribute
// {
//     protected override ValidationResult IsValid(object value, ValidationContext validationContext)
//     {
//         if (value is DateTime dateTime)
//         {
//             if (dateTime >= DateTime.Now)
//             {
//                 return new ValidationResult(ErrorMessage ?? "Date must be in the past");
//             }
//         }
//         return ValidationResult.Success;
//     }
// }