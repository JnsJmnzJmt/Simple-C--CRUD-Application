using System.ComponentModel.DataAnnotations;

namespace CRUD_student.Models.Entities
{
    public class Student
    {
        [Key]
        public int Id { get; set; }

        public string StudentNo { get; set; } = string.Empty;

        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public string Sex { get; set; } = string.Empty;

        public DateTime Birthdate { get; set; }

        public string Course { get; set; } = string.Empty;

        public int YearLevel { get; set; }

        public string Section { get; set; } = string.Empty;
    }
}