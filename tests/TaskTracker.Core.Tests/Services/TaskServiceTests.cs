using TaskTracker.Core.Models;
using TaskTracker.Core.Repositories;
using TaskTracker.Core.Services;

namespace TaskTracker.Core.Tests.Services;

public class TaskServiceTests
{
    private readonly InMemoryTaskRepository _repository;
    private readonly TaskService _service;
    private readonly DateOnly _today;
    private readonly DateOnly _tomorrow;
    private readonly DateOnly _yesterday;

    public TaskServiceTests()
    {
        _repository = new InMemoryTaskRepository();
        _service = new TaskService(_repository);
        _today = new DateOnly(2026, 11, 27);
        _tomorrow = _today.AddDays(1);
        _yesterday = _today.AddDays(-1);
    }

    [Fact]
    public void Constructor_NullArgument_ThrowsArgumentNullException()
    {
        // Given + When + Then
        Assert.Throws<ArgumentNullException>(() => new TaskService(null!));
    }

    [Fact]
    public void GetPending_SomeTaskItemsAreCompleted_ExcludesCompletedTaskItems()
    {
        // Given
        var completed = _repository.Add("task 1", Priority.Medium);
        var pending = _repository.Add("task2", Priority.Medium);

        completed.Complete();

        // When + Then
        var expected = Assert.Single(_service.GetPending());
        Assert.Same(expected, pending);
    }

    [Fact]
    public void GetOverdue_CompletedTaskWithPastDueDate_IsExcluded()
    {
        // Given
        var completedExpiredTask = _repository.Add("Completed expired task", Priority.Medium, _yesterday);
        completedExpiredTask.Complete();

        var expiredUncompletedTask = _repository.Add("Expired uncompleted task", Priority.Medium, _yesterday);

        // When + Then
        var result = Assert.Single(_service.GetOverdue(_today));
        Assert.Same(expiredUncompletedTask, result);
    }

    [Fact]
    public void GetOverdue_TaskWithoutDueDate_IsExcluded()
    {
        // Given
        var taskWithDueDate = _repository.Add("Task with due date", Priority.Medium, _yesterday);
        _repository.Add("Task without due date", Priority.Medium);

        // When + Then
        var result = Assert.Single(_service.GetOverdue(_today));
        Assert.Same(taskWithDueDate, result);
    }

    [Fact]
    public void GetOverdue_TaskWithTodayDueDate_IsExcluded()
    {
        // Given
        var includedTaskItem = _repository.Add("Task item", Priority.Medium, _yesterday);
        _repository.Add("Task with today due date", Priority.Medium, _today);

        // When + Then
        var result = Assert.Single(_service.GetOverdue(_today));
        Assert.Same(includedTaskItem, result);
    }

    [Fact]
    public void GetOverdue_MultipleTasks_ReturnsOrderedTaskItemsByDueDate()
    {
        // Given
        var latest = _repository.Add("Task", Priority.High, _yesterday);
        var middle = _repository.Add("Task", Priority.High, _yesterday.AddDays(-1));
        var earliest = _repository.Add("Task", Priority.High, _yesterday.AddDays(-2));
        TaskItem[] expected = [earliest, middle, latest];

        // When
        var result = _service.GetOverdue(_today);

        // Then
        Assert.Equal(expected, result);
    }

    [Fact]
    public void GetOverdue_TasksWithSameDueDate_ReturnsOrderedTaskItemsByPriority()
    {
        // Given
        var medium = _repository.Add("Medium priority", Priority.Medium, _yesterday);
        var low = _repository.Add("Low priority", Priority.Low, _yesterday);
        var high = _repository.Add("High priority", Priority.High, _yesterday);
        TaskItem[] expected = [high, medium, low];

        // When
        var result = _service.GetOverdue(_today);

        // Then
        Assert.Equal(expected, result);
    }

    [Fact]
    public void GetOverdue_TaskWithFutureDueDate_IsExcluded()
    {
        // Given
        var overdue = _repository.Add("Overdue", Priority.Medium, _yesterday);
        _repository.Add("Future due date", Priority.Medium, _tomorrow);

        // When + Then
        var result = Assert.Single(_service.GetOverdue(_today));
        Assert.Same(overdue, result);
    }
}
