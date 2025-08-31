using System.ComponentModel.DataAnnotations;

namespace Restful_WebAPI.Models
{
    public class Student
    {
        [Key]
        public int StudentID { get; set; }
        [Required]
        [Display(Name = "Student Name")]
        public string Name { get; set; }
        [Required]
        [Display(Name = "Total Marks")]
        [Range(1, 500)]
        public int TotalMarks { get; set; }
    }
}
