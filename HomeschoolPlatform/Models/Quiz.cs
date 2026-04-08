namespace HomeschoolPlatform.Models;

public class Quiz
{
    public string CourseId { get; set; } = "";
    public List<QuizQuestion> Questions { get; set; } = new();
}

public class QuizQuestion
{
    public string Question { get; set; } = "";
    public List<string> Choices { get; set; } = new();
    public int CorrectIndex { get; set; }
    public string Explanation { get; set; } = "";
}
