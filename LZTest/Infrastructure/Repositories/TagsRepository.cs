using LZTest.Domain.Entries;
using LZTest.Domain.Interfaces;
using LZTest.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace LZTest.Infrastructure.Repositories;

public class TagsRepository : ITagsRepository
{
    private readonly ApplicationDbContext _context;

    public TagsRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Tag>> GetOrCreateTags(params string[] tags)
    {
        var entities = await _context.Tags.Where(x => tags.Contains(x.Name)).ToListAsync();
        var newTags = tags.Except(entities.Select(x => x.Name)).ToList();

        foreach (var tag in newTags)
        {
            var entity = new Tag { Name = tag };
            _context.Tags.Add(entity);
            entities.Add(entity);
        }
        
        return entities;
    }
}