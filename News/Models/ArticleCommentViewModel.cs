using System;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace News.Models {
    public class ArticleCommentViewModel {
        [ValidateNever]
        public NewsArticle NewsArticle { get; set; }

        public CommentInputModel CommentInputModel { get; set; }
    }
}

