
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace StudentRatingMvcCore.Models
{
    public class Subject
    {
        public int SubjectId { get; set; }
        [Required]
        [StringLength(100)]
        public string? SubjectName { get; set; }
        [Range(1, 100)]
        public int MaxRating { get; set; }

        [Required]
        public int TeacherId { get; set; }
        public Teacher? Teacher { get; set; }

        public ICollection<Rating> Ratings { get; set; } = new List<Rating>();
    }
}
