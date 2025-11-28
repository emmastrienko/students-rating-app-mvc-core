
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace StudentRatingMvcCore.Models
{
    public class Student
    {
        public int StudentId { get; set; }
        [Required]
        [StringLength(50)]
        public string? FirstName { get; set; }
        [Required]
        [StringLength(50)]
        public string? LastName { get; set; }
        [StringLength(50)]
        public string? MiddleName { get; set; }
        public string? Address { get; set; }
        public string? Phone { get; set; }
        public DateTime BirthDate { get; set; }

        public ICollection<Rating> Ratings { get; set; } = new List<Rating>();
    }
}
