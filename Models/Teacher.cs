namespace APICodefirstonetomany.Models
{
    public class Teacher
    {
        public int TeacherId { get; set; }
        public string Name { get; set; }
        public string Subject { get; set; }

        // Navigation property
        public ICollection<Student> Students { get; set; }
    }
}
