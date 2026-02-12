using System.ComponentModel.DataAnnotations;

namespace MyFirstAPI.Models
{
    public class Student
    {
        public int ID { get; set; }
        public int StudentID { get; set; }
        [Required]
        public string FirstName { get; set; } = null!;
        [Required]
        public string LastName { get; set; } = null!;
        public DateOnly BirthDate { get; set; }
        public string Gender { get; set; } = null!;
        public string Major {  get; set; } = null!;
        public DateTime EnrollmentDate { get; set; }

        [Range(0,4)]
        public decimal GPA { get; set; }
        public bool IsDeleted { get; set; } = false;
    }
}
