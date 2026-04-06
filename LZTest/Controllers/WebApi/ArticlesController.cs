using LZTest.Application.Interfaces;
using LZTest.Application.Models;
using Microsoft.AspNetCore.Mvc;

namespace LZTest.Controllers.WebApi;


[ApiController]
[Route("api/[controller]")]
public class ArticlesController: ControllerBase
{
    private readonly IArticlesService _articlesService;

    public ArticlesController(IArticlesService articlesService)
    {
        _articlesService = articlesService;
    }

    /// <summary>
    /// Retrieves a paginated list of articles based on the specified page number and search query.
    /// </summary>
    /// <param name="page">The page number of the articles to retrieve. Defaults to 1 if not specified.</param>
    /// <param name="searchQuery">An optional search query string to filter articles by title or content.</param>
    /// <returns>An IActionResult containing the paginated list of articles that match the specified criteria.</returns>
    [HttpGet("list")]
    public async Task<IActionResult> GetArticlesList([FromQuery] int page = 1, [FromQuery]string? searchQuery = null)
    {
        var result = await _articlesService.GetArticlesList(page, searchQuery);
        return Ok(result);
    }

    /// <summary>
    /// Retrieves a paginated list of articles associated with the specified tag.
    /// </summary>
    /// <param name="tag">The tag used to filter articles.</param>
    /// <param name="page">The page number of the articles to retrieve. Defaults to 1 if not specified.</param>
    /// <returns>An IActionResult containing the paginated list of articles that match the specified tag or a NotFound result if none are found.</returns>
    [HttpGet("list/{tag}")]
    public async Task<IActionResult> GetArticlesListByTag([FromRoute] string tag, [FromQuery] int page = 1)
    {
        var result = await _articlesService.GetArticlesListByTag(tag, page);
        if (result == null)
            return NotFound();
        return Ok(result);
    }

    /// <summary>
    /// Retrieves the details of a specific article based on its unique identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the article to retrieve.</param>
    /// <returns>An IActionResult containing the details of the specified article, or a NotFound result if the article does not exist.</returns>
    [HttpGet("{id}")]
    public async Task<IActionResult> GetArticleDetails([FromRoute] int id)
    {
        var result = await _articlesService.GetArticleDetails(id);
        if (result == null)
            return NotFound();
        return Ok(result);
    }

    /// <summary>
    /// Creates a new article based on the provided request data.
    /// </summary>
    /// <param name="request">An object containing the details of the article to create, such as title, content, creation date, published status, and tags.</param>
    /// <returns>An IActionResult containing the details of the created article.</returns>
    [HttpPost]
    public async Task<IActionResult> CreateArticle([FromBody] ArticleCommonRequest request)
    {
        var result = await _articlesService.CreateArticle(request);
        return Ok(result);
    }

    /// <summary>
    /// Deletes an article with the specified identifier.
    /// </summary>
    /// <param name="id">The identifier of the article to delete.</param>
    /// <returns>An IActionResult indicating the success of the operation. If the article is found and deleted, returns NoContent. If the article is not found, returns BadRequest with an error message.</returns>
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteArticle([FromRoute] int id)
    {
        return await _articlesService.DeleteArticle(id) ?  NoContent() : BadRequest("Article not found");
    }

    /// <summary>
    /// Updates an existing article identified by the specified ID with the provided details.
    /// </summary>
    /// <param name="id">The unique identifier of the article to update.</param>
    /// <param name="request">An object containing the updated article details, such as title, content, and tags.</param>
    /// <returns>An IActionResult containing the updated article if successful, or a NotFound result if the article is not found.</returns>
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateArticle([FromRoute] int id, [FromBody] ArticleCommonRequest request)
    {
        var result = await _articlesService.UpdateArticle(id, request);
        if (result == null)
        {
            return NotFound();
        }
        return Ok(result);
    }
}