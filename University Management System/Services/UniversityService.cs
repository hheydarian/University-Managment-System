using University_Management_System.Domain;

namespace University_Management_System.Services;

public class UniversityService : IUniversityService
{
    private readonly List<Student> _student = new();
    private readonly List<Course> _course = new();
    private readonly List<CourseGrade> _grade = new();
    public void ShowAveragePerCourse(List<Course> courses, List<CourseGrade> grades)
    {
        var average = grades
            .GroupBy(g => g.Student)
            .Select(group => new
            {
                StudentName = group.Key.Name,
                Average = group.Average(g => g.Grade)
            });
        foreach (var item in average)
        {
            Console.WriteLine($"{item.StudentName}: {item.Average:F1}");
        }
    }

    public void ShowAveragePerStudent(List<Student> students, List<CourseGrade> grades)
    {
        throw new NotImplementedException();
    }

    public void ShowBestCourse(List<Course> courses, List<CourseGrade> grades)
    {
        throw new NotImplementedException();
    }

    public void ShowBestStudent(List<Student> students, List<CourseGrade> grades)
    {
        throw new NotImplementedException();
    }

    public void ShowPassedStudents(List<Student> students, List<CourseGrade> grades)
    {
        var passed = grades
            .Where(g => g.Grade >= 12)
            .Select(s => s.Student.Name)
            .Distinct();
        foreach (var name in passed)
        {
            Console.WriteLine($"{name} is Passed.");
        }

    }
}
