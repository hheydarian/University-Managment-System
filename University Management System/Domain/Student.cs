namespace University_Management_System.Domain;

public class Student
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Major { get; set; }
    public List<CourseGrade> Grades { get; set; } = new();

}
