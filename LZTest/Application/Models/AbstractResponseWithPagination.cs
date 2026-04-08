namespace LZTest.Application.Models;

public abstract class AbstractResponseWithPagination
{
    public int Page { get; set; }
    public bool HasNextPage { get; set; }
}