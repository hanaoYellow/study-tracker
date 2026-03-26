namespace StudyTracker.Models;

public class StudyRecord
{
    public int Id { get; set; }
    public string Subject { get; set; } = string.Empty;
    public int StudyMinutes { get; set; }
    public int? Score { get; set; }
    public DateOnly StudyDate { get; set; }
    public string? Memo { get; set; }
}
