using System.Runtime.Serialization;
using Microsoft.OpenApi.Attributes;

namespace LZTest.Domain.Enums;

public enum PublishedStatusesEnum
{
    [EnumMember(Value = "Not Published")]
    [Display("Not Published")]
    NotPublished = 0,
    
    
    [EnumMember(Value = "Published")]
    [Display("Published")]
    Published
}