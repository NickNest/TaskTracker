namespace TaskTracker.Data;

public static class StatusExtensions
{
    public static string ToStatusString(this Status status)
    {
        return status switch
        {
            Status.None => "none",
            Status.Todo => "todo",
            Status.InProgress => "in-progress",
            Status.Done => "done",
            _ => throw new ArgumentOutOfRangeException(nameof(status), status, "Unknown status value.")
        };
    }

    public static Status ToStatus(this string value)
    {
        if (value.TryToStatus(out var status))
        {
            return status;
        }

        Console.WriteLine($"Unknown status value: {value}");
        return Status.None;
    }

    public static bool TryToStatus(this string? value, out Status status)
    {
        status = Status.None;

        if (string.IsNullOrWhiteSpace(value))
        {
            return false;
        }

        var normalized = value.Trim().ToLowerInvariant().Replace("-", "_").Replace(" ", "_");

        status = normalized switch
        {
            "none" => Status.None,
            "todo" => Status.Todo,
            "in_progress" => Status.InProgress,
            "done" => Status.Done,
            _ => Status.None
        };

        return status != Status.None || normalized == "none";
    }
}
