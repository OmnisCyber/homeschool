using HomeschoolPlatform.Models;
using Microsoft.JSInterop;
using System.Text.Json;

namespace HomeschoolPlatform.Services;

public class ProgressService
{
    private readonly IJSRuntime _js;
    private readonly StudentService _studentService;
    private const string ProgressKey = "homeschool_progress";
    private Progress? _progress;

    public ProgressService(IJSRuntime js, StudentService studentService)
    {
        _js = js;
        _studentService = studentService;
    }

    public async Task<Progress> GetProgressAsync()
    {
        if (_progress != null) return _progress;
        try
        {
            var json = await _js.InvokeAsync<string?>("localStorage.getItem", ProgressKey);
            if (!string.IsNullOrEmpty(json))
                _progress = JsonSerializer.Deserialize<Progress>(json);
        }
        catch { }
        _progress ??= new Progress { StudentName = _studentService.CurrentStudent?.Name ?? "" };
        return _progress;
    }

    public async Task CompleteLesson(string courseId, string lessonId)
    {
        var progress = await GetProgressAsync();
        var student = _studentService.CurrentStudent;
        if (student == null) return;

        if (!student.CompletedLessons.Contains(lessonId))
        {
            student.CompletedLessons.Add(lessonId);
            student.TotalPoints += 10;
            if (!progress.CourseProgress.ContainsKey(courseId))
                progress.CourseProgress[courseId] = 0;
            progress.CourseProgress[courseId]++;
        }

        await SaveProgressAsync(progress);
        await _studentService.SaveStudentAsync(student);
    }

    public async Task CompleteCourse(string courseId)
    {
        var progress = await GetProgressAsync();
        var student = _studentService.CurrentStudent;
        if (student == null) return;

        if (!student.CompletedCourses.Contains(courseId))
        {
            student.CompletedCourses.Add(courseId);
            student.TotalPoints += 100;
            progress.CompletedCourses.Add(courseId);
            progress.TotalPoints += 100;
            await CheckAchievements(student);
        }

        await SaveProgressAsync(progress);
        await _studentService.SaveStudentAsync(student);
    }

    private async Task CheckAchievements(Student student)
    {
        var count = student.CompletedCourses.Count;
        var achievements = new Dictionary<int, string>
        {
            { 1, "Seeker of Wisdom 🦉" },
            { 3, "Apprentice Scholar ⚡" },
            { 5, "Child of the Muses 🎭" },
            { 8, "Keeper of Ancient Lore 🌿" }
        };

        if (achievements.TryGetValue(count, out var badge))
        {
            if (!student.Achievements.Contains(badge))
                student.Achievements.Add(badge);
        }

        // Category achievements
        if (student.CompletedCourses.Any(c => c.Contains("mythology")))
            if (!student.Achievements.Contains("Myth Master 🏛️"))
                student.Achievements.Add("Myth Master 🏛️");

        if (student.CompletedCourses.Any(c => c.Contains("ai") || c.Contains("logic")))
            if (!student.Achievements.Contains("Digital Oracle 🔮"))
                student.Achievements.Add("Digital Oracle 🔮");

        await Task.CompletedTask;
    }

    public async Task<int> GetLessonsCompleted(string courseId)
    {
        var progress = await GetProgressAsync();
        return progress.CourseProgress.TryGetValue(courseId, out var count) ? count : 0;
    }

    private async Task SaveProgressAsync(Progress progress)
    {
        _progress = progress;
        var json = JsonSerializer.Serialize(progress);
        await _js.InvokeVoidAsync("localStorage.setItem", ProgressKey, json);
    }
}
