
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace StudentRatingMvcCore.Models
{
    public class Teacher
    {
        public int TeacherId { get; set; }
        [Required]
        [StringLength(50)]
        public string? FirstName { get; set; }
        [Required]
        [StringLength(50)]
        public string? LastName { get; set; }
        [StringLength(50)]
        public string? MiddleName { get; set; }

        public ICollection<Subject> Subjects { get; set; } = new List<Subject>();
    }
}
