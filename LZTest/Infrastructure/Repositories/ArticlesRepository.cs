using LZTest.Application.Models;
using LZTest.Domain.Entries;
using LZTest.Domain.Interfaces;
using LZTest.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace LZTest.Infrastructure.Repositories;

public class ArticlesRepository : IArticlesRepository
{
    private readonly ApplicationDbContext _context;
    private readonly ITagsRepository _tagsRepository;

    public ArticlesRepository(ApplicationDbContext context, ITagsRepository tagsRepository)
    {
        _context = context;
        _tagsRepository = tagsRepository;
    }

    public IQueryable<Article> GetArticlesList(string? searchQuery)
    {
        var query = _context.Articles
            .Include(a => a.Tags)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchQuery))
        {
            searchQuery = searchQuery.ToLower();
            query = query.Where(a => EF.Functions.ILike(a.Title, $"%{searchQuery}%"));
        }

        return query.OrderByDescending(x => x.Id);
    }

    public IQueryable<Article> GetArticlesListByTag(string tag)
    {
        var query = _context.Tags.Include(x => x.Articles)
            .ThenInclude(a => a.Tags)
            .Where(x => x.Name == tag)
            .SelectMany(x => x.Articles)
            .AsQueryable();

        return query;
    }

    public Task<Article?> GetArticleById(int id)
    {
        var result = _context.Articles.Include(a => a.Tags).FirstOrDefaultAsync(a => a.Id == id);
        return result;
    }

    public async Task<Article> Create(ArticleCommonRequest request)
    {
        var tagsStr = ConvertStrToTagsArray(request);
        
        var tags = tagsStr.Any() ?  await _tagsRepository.GetOrCreateTags(tagsStr) : new List<Tag>();
        var article = new Article
        {
            Title = request.Title,
            Content = request.Content,
            CreateDate = GetUTCDate(request.CreateDate),
            PublishedStatus = request.PublishedStatus,
            Tags = tags
        };
        _context.Articles.Add(article);

        await _context.SaveChangesAsync();
        return article;
    }

    private string[] ConvertStrToTagsArray(ArticleCommonRequest request)
    {
        return request.Tags == null 
            ? Array.Empty<string>() 
            : request.Tags.Split(' ').Select(x => x.Trim().Trim('#'))
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .ToArray();
    }

    public async Task<bool> DeleteArticle(int id)
    {
        var artile = await _context.Articles.FirstOrDefaultAsync(a => a.Id == id);
        if (artile == null)
        {
            return false;
        }
        _context.Articles.Remove(artile);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<Article?> UpdateArticle(int id, ArticleCommonRequest request)
    {
        var article = await _context.Articles
            .Include(a => a.Tags)
            .FirstOrDefaultAsync(a => a.Id == id);
        if (article==null)
        {
            return null;
        }
        
        var tagsStr = ConvertStrToTagsArray(request);
        
        var tags = tagsStr.Any() ?  await _tagsRepository.GetOrCreateTags(tagsStr) : new List<Tag>();

        article.Title = request.Title;
        article.Content = request.Content;
        article.CreateDate = GetUTCDate(request.CreateDate);
        article.PublishedStatus = request.PublishedStatus;
        article.Tags = tags;
        _context.Articles.Update(article);
        await _context.SaveChangesAsync();
        return article;
    }

    private DateTime GetUTCDate(DateTime requestCreateDate)
    {
        var ticks = requestCreateDate.Ticks;
        return new DateTime(ticks, DateTimeKind.Utc);
    }
}