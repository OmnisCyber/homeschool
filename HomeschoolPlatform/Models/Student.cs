namespace HomeschoolPlatform.Models;

public class Student
{
    public string Name { get; set; } = "";
    public int Grade { get; set; } = 1;
    public List<string> CompletedLessons { get; set; } = new();
    public List<string> CompletedCourses { get; set; } = new();
    public int TotalPoints { get; set; } = 0;
    public List<string> Achievements { get; set; } = new();
}
