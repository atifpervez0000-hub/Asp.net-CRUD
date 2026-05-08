using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace AspNetCoreCrudDemo.Models
{
    public class Student
    {
        [Key]
        [Display(Name="StudentID")]
        public int StudentID { get; set; }
        [Required]
        [Display(Name = "Student Name")]
        public string Name { get; set; }
        public string Email {  get; set; }
        public string Course { get; set; }
        [Required]
        [Display(Name = "Enrollment Date")]
        public DateTime EnrollmentDate { get; set; }
    }
}
