using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using News.Models;
using News.Repositories;

namespace News.Controllers {
    public class AdminController : Controller {

        public IActionResult AdminPanel() {
            return View();
        }

        [HttpGet]
        public IActionResult CreateNews() {
            return View();
        }

        [HttpPost]
        public IActionResult CreateNews(NewsArticle newsArticle) {
            if (newsArticle.Thumbnail != null) {
                var extension = Path.GetExtension(newsArticle.Thumbnail.FileName).ToLower();

                string[] imageExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".bmp", ".webp", ".svg" };

                if (!imageExtensions.Contains(extension)) {
                    ModelState.AddModelError("Thumbnail", "Only image are allowed.");
                }
            }

            if (!ModelState.IsValid) {
                return View(newsArticle);
            }

            if (newsArticle.Thumbnail != null) {
                string fileName = Guid.NewGuid() + Path.GetExtension(newsArticle.Thumbnail.FileName);

                string path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/img", fileName);

                using (FileStream stream = new FileStream(path, FileMode.Create)) {
                    newsArticle.Thumbnail.CopyTo(stream);
                }

                newsArticle.ThumbnailPath = fileName;
            }

            NewsRepository.AddNewsArticle(newsArticle);
            return RedirectToAction("AdminPanel");
        }

        [HttpGet]
        public IActionResult Edit(int? id) {
            if (id == null) {
                return RedirectToAction("AdminPanel");
            }

            return View(NewsRepository.GetNewsArticle((int)id));
        }

        [HttpPost]
        public IActionResult Edit(NewsArticle newsArticle) {
            if (newsArticle.Thumbnail != null) {
                var extension = Path.GetExtension(newsArticle.Thumbnail.FileName).ToLower();

                string[] imageExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".bmp", ".webp", ".svg" };

                if (!imageExtensions.Contains(extension)) {
                    ModelState.AddModelError("Thumbnail", "Only image are allowed.");
                }
            }

            if (!ModelState.IsValid) {
                return View(newsArticle);
            } 

            if (newsArticle.Thumbnail != null) {
                string fileName = Guid.NewGuid() + Path.GetExtension(newsArticle.Thumbnail.FileName);

                string path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/img", fileName);

                using (FileStream stream = new FileStream(path, FileMode.Create)) {
                    newsArticle.Thumbnail.CopyTo(stream);
                }

                newsArticle.ThumbnailPath = fileName;
            }

            NewsRepository.AddNewsArticle(newsArticle);
            return RedirectToAction("AdminPanel");
        }

        public IActionResult Delete(int? id) {
            if (id != null)
                NewsRepository.DeleteNews((int)id);

            return RedirectToAction("AdminPanel");
        }
    }
}