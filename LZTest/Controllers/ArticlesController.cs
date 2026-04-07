using LZTest.Application.Interfaces;
using LZTest.Application.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LZTest.Infrastructure.Data;

namespace LZTest.Controllers
{
    public class ArticlesController : Controller
    {
        private readonly IArticlesService _articlesService;

        public ArticlesController(IArticlesService articlesService)
        {
            _articlesService = articlesService;
        }

        // GET: Articles
        public async Task<IActionResult> Index()
        {
            var result = await _articlesService.GetArticlesList(1, null);
            return View(result);
        }

        [HttpPost]
        public async Task<IActionResult> Index([Bind("SearchQuery")] ArticlesListResponseModel model)
        {
            if (string.IsNullOrEmpty(model.SearchQuery))
            {
                return RedirectToAction(nameof(Index));
            }

            var result = await _articlesService.GetArticlesList(1, model.SearchQuery);
            return View(result);
        }

        [HttpGet]
        public async Task<IActionResult> Tags(string tag)
        {
            tag = tag.Trim().Trim('#');
            if (string.IsNullOrEmpty(tag))
            {
                return RedirectToAction(nameof(Index));
            }

            ViewData["Tag"] = tag;
            var result = await _articlesService.GetArticlesListByTag(tag, 1);
            return View(result);
        }

        // GET: Articles/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var article = await _articlesService.GetArticleDetails(id.Value);
            if (article == null)
            {
                return NotFound();
            }

            return View(article);
        }

        // GET: Articles/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Articles/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("Title,Content,CreateDate,PublishedStatus,Tags")]
            ArticleCommonRequest article)
        {
            if (ModelState.IsValid)
            {
                var result = await _articlesService.CreateArticle(article);
                return RedirectToAction(nameof(Index));
            }

            return View(article);
        }

        // GET: Articles/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var article = await _articlesService.GetArticleDetails(id.Value);
            if (article == null)
            {
                return NotFound();
            }

            return View(article);
        }

        // POST: Articles/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id,
            [Bind("Title,Content,CreateDate,PublishedStatus,Tags")]
            ArticleCommonRequest model)
        {
            if (ModelState.IsValid)
            {
                await _articlesService.UpdateArticle(id, model);
                return RedirectToAction(nameof(Index));
            }

            var article = await _articlesService.GetArticleDetails(id);

            return View(article);
        }

        // GET: Articles/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var article = await _articlesService.GetArticleDetails(id.Value);
            if (article == null)
            {
                return NotFound();
            }

            return View(article);
        }

        // POST: Articles/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _articlesService.DeleteArticle(id);

            return RedirectToAction(nameof(Index));
        }
    }
}