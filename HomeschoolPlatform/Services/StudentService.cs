using HomeschoolPlatform.Models;
using Microsoft.JSInterop;
using System.Text.Json;

namespace HomeschoolPlatform.Services;

public class StudentService
{
    private readonly IJSRuntime _js;
    private const string StorageKey = "homeschool_student";
    private Student? _current;

    public StudentService(IJSRuntime js)
    {
        _js = js;
    }

    public Student? CurrentStudent => _current;

    public async Task<Student?> LoadStudentAsync()
    {
        try
        {
            var json = await _js.InvokeAsync<string?>("localStorage.getItem", StorageKey);
            if (!string.IsNullOrEmpty(json))
            {
                _current = JsonSerializer.Deserialize<Student>(json);
            }
        }
        catch { }
        return _current;
    }

    public async Task SaveStudentAsync(Student student)
    {
        _current = student;
        var json = JsonSerializer.Serialize(student);
        await _js.InvokeVoidAsync("localStorage.setItem", StorageKey, json);
    }

    public async Task UpdateStudentAsync(Action<Student> update)
    {
        if (_current == null) return;
        update(_current);
        await SaveStudentAsync(_current);
    }

    public async Task ClearStudentAsync()
    {
        _current = null;
        await _js.InvokeVoidAsync("localStorage.removeItem", StorageKey);
    }

    public bool IsLoggedIn => _current != null && !string.IsNullOrEmpty(_current.Name);
}
