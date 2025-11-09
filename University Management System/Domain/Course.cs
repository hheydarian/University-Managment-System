namespace University_Management_System.Domain;

public class Course
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int Units { get; set; }
    public List<CourseGrade> Grades { get; set; } = new();
}
