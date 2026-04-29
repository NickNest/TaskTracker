namespace TaskTracker.Data;

public class TaskEntity()
{
    public int Id { get; set; } = 0;
    public string Description { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = default;
    public DateTime UpdatedAt { get; set; } = default;
}
