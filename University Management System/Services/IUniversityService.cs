using University_Management_System.Domain;

namespace University_Management_System.Services;

public interface IUniversityService
{
    
    void ShowPassedStudents(List<Student> students, List<CourseGrade> grades);
    void ShowAveragePerStudent(List<Student> students, List<CourseGrade> grades);
    void ShowAveragePerCourse(List<Course> courses, List<CourseGrade> grades);
    void ShowBestStudent(List<Student> students, List<CourseGrade> grades);
    void ShowBestCourse(List<Course> courses, List<CourseGrade> grades);
}
