using TaskManagement.Api.DTOs;
using TaskManagement.Api.Models;
using TaskManagement.Api.Repositories;

namespace TaskManagement.Api.Services;

public class TaskService : ITaskService
{
    private readonly ITaskRepository _taskRepository;
    private readonly ITagRepository _tagRepository;

    public TaskService(ITaskRepository taskRepository, ITagRepository tagRepository)
    {
        _taskRepository = taskRepository;
        _tagRepository = tagRepository;
    }

    public async Task<TaskResponseDto?> GetTaskByIdAsync(int id)
    {
        var task = await _taskRepository.GetByIdAsync(id);
        return task == null ? null : MapToResponseDto(task);
    }

    public async Task<IEnumerable<TaskResponseDto>> GetAllTasksAsync(
        string? status,
        string? priority,
        string? tag,
        string? sortBy,
        bool isDescending,
        int pageNumber,
        int pageSize)
    {
        var tasks = await _taskRepository.GetAllAsync(status, priority, tag, sortBy, isDescending, pageNumber, pageSize);
        return tasks.Select(MapToResponseDto);
    }

    public async Task<TaskResponseDto> CreateTaskAsync(CreateTaskDto createTaskDto)
    {
        var task = new TaskItem
        {
            Title = createTaskDto.Title,
            Description = createTaskDto.Description,
            Status = Enum.Parse<Models.TaskStatus>(createTaskDto.Status, true),
            Priority = Enum.Parse<TaskPriority>(createTaskDto.Priority, true),
            CreatedAt = DateTime.UtcNow
        };

        if (createTaskDto.Tags != null && createTaskDto.Tags.Any())
        {
            foreach (var tagName in createTaskDto.Tags)
            {
                var tag = await _tagRepository.GetByNameAsync(tagName);
                if (tag == null)
                {
                    tag = new Tag { Name = tagName };
                    await _tagRepository.AddAsync(tag);
                }
                task.TaskTags.Add(new TaskTag { Task = task, Tag = tag });
            }
        }

        await _taskRepository.AddAsync(task);
        return MapToResponseDto(task);
    }

    public async Task<TaskResponseDto?> UpdateTaskAsync(int id, UpdateTaskDto updateTaskDto)
    {
        var task = await _taskRepository.GetByIdAsync(id);
        if (task == null) return null;

        if (updateTaskDto.Title != null) task.Title = updateTaskDto.Title;
        if (updateTaskDto.Description != null) task.Description = updateTaskDto.Description;
        if (updateTaskDto.Status != null) task.Status = Enum.Parse<Models.TaskStatus>(updateTaskDto.Status, true);
        if (updateTaskDto.Priority != null) task.Priority = Enum.Parse<TaskPriority>(updateTaskDto.Priority, true);

        if (updateTaskDto.Tags != null)
        {
            var existingTags = task.TaskTags.Select(tt => tt.Tag.Name).ToList();
            var newTags = updateTaskDto.Tags;

            // Tags to remove
            var tagsToRemove = task.TaskTags.Where(tt => !newTags.Contains(tt.Tag.Name, StringComparer.OrdinalIgnoreCase)).ToList();
            foreach (var tt in tagsToRemove)
            {
                task.TaskTags.Remove(tt);
            }

            // Tags to add
            var tagsToAdd = newTags.Where(t => !existingTags.Contains(t, StringComparer.OrdinalIgnoreCase)).ToList();
            foreach (var tagName in tagsToAdd)
            {
                var tag = await _tagRepository.GetByNameAsync(tagName);
                if (tag == null)
                {
                    tag = new Tag { Name = tagName };
                    await _tagRepository.AddAsync(tag);
                }
                task.TaskTags.Add(new TaskTag { TaskId = task.Id, TagId = tag.Id });
            }
        }

        await _taskRepository.UpdateAsync(task);
        return MapToResponseDto(task);
    }

    public async Task<bool> DeleteTaskAsync(int id)
    {
        var task = await _taskRepository.GetByIdAsync(id);
        if (task == null) return false;

        await _taskRepository.DeleteAsync(id);
        return true;
    }

    private static TaskResponseDto MapToResponseDto(TaskItem task)
    {
        return new TaskResponseDto
        {
            Id = task.Id,
            Title = task.Title,
            Description = task.Description,
            Status = task.Status.ToString(),
            Priority = task.Priority.ToString(),
            CreatedAt = task.CreatedAt,
            Tags = task.TaskTags.Select(tt => new TagDto
            {
                Id = tt.TagId,
                Name = tt.Tag.Name
            }).ToList()
        };
    }
}
