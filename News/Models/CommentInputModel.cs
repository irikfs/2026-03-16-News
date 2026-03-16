using System;
using System.ComponentModel.DataAnnotations;

namespace News.Models {
    public class CommentInputModel {
        [Required(ErrorMessage = "First name is required")]
        [RegularExpression(@"^[a-zA-Z\s\-']{2,20}$", ErrorMessage = "Invalid characters in first name")]
        public string FirstName {
            get; set;
        }

        [Required(ErrorMessage = "Last name is required")]
        [RegularExpression(@"^[a-zA-Z\s\-']{2,20}$", ErrorMessage = "Invalid characters in last name")]
        public string LastName {
            get; set;
        }

        [Required(ErrorMessage = "Comment content cannot be empty")]
        public string Content {
            get; set;
        }
    }
}

