using System.ComponentModel.DataAnnotations.Schema;

namespace APICodefirstonetomany.Models
{
    public class Student
    {
        public int StudentId { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }

        // Foreign key
        public int TeacherId { get; set; }


        // Navigation property
        [ForeignKey("TeacherId")]
        public Teacher? Teacher { get; set; }
    }
}
