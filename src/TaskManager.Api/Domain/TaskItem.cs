namespace TaskManager.Api.Domain;

public class TaskItem
{
    public const int TitleMaxLength = 200;

    public Guid Id { get; }
    public string Title { get; private set; }
    public string? Description { get; private set; }
    public TaskPriority Priority { get; private set; }
    public DateTime CreatedAtUtc { get; }
    public DateTime? CompletedAtUtc { get; private set; }

    public bool IsCompleted => CompletedAtUtc is not null;

    public TaskItem(string title, string? description = null, TaskPriority priority = TaskPriority.Medium)
    {
        Id = Guid.CreateVersion7();
        Title = ValidateTitle(title);
        Description = NormalizeDescription(description);
        Priority = ValidatePriority(priority);
        CreatedAtUtc = DateTime.UtcNow;
    }

    public void Rename(string newTitle) => Title = ValidateTitle(newTitle);

    public void ChangeDescription(string? newDescription) => Description = NormalizeDescription(newDescription);

    public void ChangePriority(TaskPriority newPriority) => Priority = ValidatePriority(newPriority);

    public void Complete()
    {
        if (IsCompleted)
        {
            throw new InvalidOperationException("The task is already completed.");
        }

        CompletedAtUtc = DateTime.UtcNow;
    }

    public void Reopen()
    {
        if (!IsCompleted)
        {
            throw new InvalidOperationException("The task is not completed.");
        }

        CompletedAtUtc = null;
    }

    private static string ValidateTitle(string title)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);

        var trimmed = title.Trim();
        if (trimmed.Length > TitleMaxLength)
        {
            throw new ArgumentException($"The title cannot exceed {TitleMaxLength} characters.", nameof(title));
        }

        return trimmed;
    }

    private static string? NormalizeDescription(string? description) =>
        string.IsNullOrWhiteSpace(description) ? null : description.Trim();

    private static TaskPriority ValidatePriority(TaskPriority priority)
    {
        if (!Enum.IsDefined(priority))
        {
            throw new ArgumentOutOfRangeException(nameof(priority), priority, "Invalid task priority.");
        }

        return priority;
    }
}
