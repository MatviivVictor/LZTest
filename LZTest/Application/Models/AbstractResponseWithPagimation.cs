namespace LZTest.Application.Models;

public abstract class AbstractResponseWithPagimation
{
    public int Page { get; set; }
    public bool HasNextPage { get; set; }
}