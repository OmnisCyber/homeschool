namespace HomeschoolPlatform.Models;

public class Lesson
{
    public string Id { get; set; } = "";
    public string Title { get; set; } = "";
    public string Content { get; set; } = "";
    public string ActivityPrompt { get; set; } = "";
    public LessonType Type { get; set; } = LessonType.Reading;
    public List<string> Vocabulary { get; set; } = new();
    public List<FlashCard> FlashCards { get; set; } = new();
}

public enum LessonType
{
    Reading,
    Activity,
    Video,
    Interactive
}

public class FlashCard
{
    public string Term { get; set; } = "";
    public string Definition { get; set; } = "";
}
