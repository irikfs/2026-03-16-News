using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using News.Repositories;
using News.Models;

namespace News.Controllers {
    public class NewsController : Controller {

        public IActionResult Index() {
            return View(NewsRepository.GetAllNews());
        }

        public IActionResult FilterNews(string searchTerm, string category, string sort) {
            List<NewsArticle> newsArticles = NewsRepository.GetAllNews();

            if (!string.IsNullOrEmpty(searchTerm))
                newsArticles = newsArticles.Where(a => a.Title.ToLower().Contains(searchTerm.ToLower()))
                                           .ToList();

            if (category != null && !category.Equals("all"))
                newsArticles = newsArticles.Where(a => a.Category.ToString().ToLower().Equals(category.ToLower()))
                                           .ToList();

            switch (sort) {
                case "newerFirst":
                    newsArticles = newsArticles.OrderByDescending(a => a.CreatedTime)
                                               .ToList();
                    break;
                case "olderFirst":
                    newsArticles = newsArticles.OrderBy(a => a.CreatedTime)
                                               .ToList();
                    break;
            }

            return PartialView("../Partials/_NewsCardsPartial", newsArticles);
        }

        public IActionResult Article(int id, ArticleCommentViewModel model) {
            NewsArticle? newsArticle = NewsRepository.GetNewsArticle(id);

            if (newsArticle == null)
                return RedirectToAction("Index");

            model.NewsArticle = newsArticle;

            return View(model);
        }

        [HttpPost]
        public IActionResult AddComment(int id, CommentInputModel input) {
            NewsArticle? newsArticle = NewsRepository.GetNewsArticle(id);
            if (newsArticle == null)
                return RedirectToAction("Index");

            var model = new ArticleCommentViewModel {
                NewsArticle = newsArticle,
                CommentInputModel = input
            };

            if (!ModelState.IsValid) {
                return View("Article", model);
            }

            Comment comment = new(input.FirstName, input.LastName, input.Content);
            newsArticle.Comments.Add(comment);

            return RedirectToAction("Article", new { id });
        }
    }
}

