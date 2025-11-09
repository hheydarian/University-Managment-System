namespace University_Management_System.Domain;

public class CourseGrade
{
    public Student Student { get; set; }
    public Course Course { get; set; }
    public int Grade { get; set; }
}
