using LZTest.Domain.Entries;

namespace LZTest.Domain.Interfaces;

public interface ITagsRepository
{
    Task<List<Tag>> GetOrCreateTags(params string[] tags);
}