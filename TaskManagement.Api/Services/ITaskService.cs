using TaskManagement.Api.DTOs;

namespace TaskManagement.Api.Services;

public interface ITaskService
{
    Task<TaskResponseDto?> GetTaskByIdAsync(int id);
    Task<IEnumerable<TaskResponseDto>> GetAllTasksAsync(
        string? status,
        string? priority,
        string? tag,
        string? sortBy,
        bool isDescending,
        int pageNumber,
        int pageSize);
    Task<TaskResponseDto> CreateTaskAsync(CreateTaskDto createTaskDto);
    Task<TaskResponseDto?> UpdateTaskAsync(int id, UpdateTaskDto updateTaskDto);
    Task<bool> DeleteTaskAsync(int id);
}
