using System.Collections.Concurrent;
using TaskManager.Api.Domain;

namespace TaskManager.Api.Repositories;

public class InMemoryTaskRepository : ITaskRepository
{
    private readonly ConcurrentDictionary<Guid, TaskItem> _tasks = new();

    public Task<IReadOnlyList<TaskItem>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<TaskItem> result = _tasks.Values
            .OrderBy(task => task.CreatedAtUtc)
            .ToList();

        return Task.FromResult(result);
    }

    public Task<TaskItem?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        _tasks.TryGetValue(id, out var task);
        return Task.FromResult(task);
    }

    public Task AddAsync(TaskItem task, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(task);

        if (!_tasks.TryAdd(task.Id, task))
        {
            throw new InvalidOperationException($"A task with id '{task.Id}' already exists.");
        }

        return Task.CompletedTask;
    }

    public Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var removed = _tasks.TryRemove(id, out _);
        return Task.FromResult(removed);
    }
}
