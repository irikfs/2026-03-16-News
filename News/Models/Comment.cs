using System;
using System.ComponentModel.DataAnnotations;

namespace News.Models {
    public class Comment {
        static int _id = 1;

        public int ID { get; init; }
        public DateTime CreatedTime { get; init; }

        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Content { get; set; }

        public Comment() {
            ID = _id++;
            CreatedTime = DateTime.Now;
        }

        public Comment(string firstName,
                       string lastName,
                       string content) : this() {
            FirstName = firstName;
            LastName = lastName;
            Content = content;
        }

        public Comment(string firstName,
                       string lastName,
                       string content,
                       DateTime createdTime
                       ) : this(firstName,
                                lastName,
                                content) {
            CreatedTime = createdTime;
        }
    }
}

