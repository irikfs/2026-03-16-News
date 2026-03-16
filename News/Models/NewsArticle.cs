using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using News.Enums;

namespace News.Models {
    public class NewsArticle {
        static int _id = 1;

        public int ID { get; init; }
        public DateTime CreatedTime { get; init; }

        [Required]
        public Category Category { get; set; }

        [Required]
        public string Title { get; set; }

        [Required]
        public string Content { get; set; }

        [Required]
        public IFormFile Thumbnail { get; set; }

        public string? ThumbnailPath { get; set; }

        [ValidateNever]
        public List<Comment> Comments { get; set; }

        public NewsArticle() {
            ID = _id++;
            CreatedTime = DateTime.Now;
            Comments = new();
        }

        public NewsArticle(string title,
                           string content,
                           Category category,
                           List<Comment> comments) : this() {
            Category = category;
            Title = title;
            Content = content;
            Comments = comments;
        }

        public NewsArticle(string title,
                           string content,
                           Category category,
                           List<Comment> comments,
                           DateTime createdTime
                          ) : this(title,
                                   content,
                                   category,
                                   comments) {
            CreatedTime = createdTime;
        }
    }
}

