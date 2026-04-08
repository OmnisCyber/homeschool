namespace HomeschoolPlatform.Models;

public class Course
{
    public string Id { get; set; } = "";
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public string Category { get; set; } = "";
    public string Track { get; set; } = ""; // "Classical" or "Alternative"
    public string AlternativeCourseId { get; set; } = ""; // paired course
    public int MinGrade { get; set; } = 1;
    public int MaxGrade { get; set; } = 8;
    public string IconEmoji { get; set; } = "📚";
    public string Theme { get; set; } = "";
    public List<Lesson> Lessons { get; set; } = new();
    public Quiz? FinalQuiz { get; set; }
    public string MontessoriActivity { get; set; } = "";
}
