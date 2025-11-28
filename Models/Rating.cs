
using System;
using System.ComponentModel.DataAnnotations;

namespace StudentRatingMvcCore.Models
{
    public class Rating
    {
        public int RatingId { get; set; }

        // FK to Student
        public int StudentId { get; set; }
        public Student? Student { get; set; }

        // FK to Subject
        public int SubjectId { get; set; }
        public Subject? Subject { get; set; }

        [Range(1, 12)]
        public int RatingMonth { get; set; }

        [Range(1, 100)]
        public int RatingValue { get; set; }   
    }
}
