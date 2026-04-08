namespace HomeschoolPlatform.Models;

public class Progress
{
    public string StudentName { get; set; } = "";
    public Dictionary<string, int> CourseProgress { get; set; } = new(); // courseId -> lessons completed
    public List<string> CompletedCourses { get; set; } = new();
    public int TotalPoints { get; set; }
}
