namespace TaskTracker.Data;

public struct TaskEntity()
{
    public int Id { get; set; } = 0;
    public string Description { get; set; } = string.Empty;
    public Status Status { get; set; } = Status.in_progress;
    public DateTime CreatedAt { get; set; } = default;
    public DateTime UpdatedAt { get; set; } = default;
}
