using Microsoft.EntityFrameworkCore;
using TaskManagement.Api.Data;
using TaskManagement.Api.Models;

namespace TaskManagement.Api.Repositories;

public class TaskRepository : ITaskRepository
{
    private readonly AppDbContext _context;

    public TaskRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<TaskItem?> GetByIdAsync(int id)
    {
        return await _context.Tasks
            .Include(t => t.TaskTags)
            .ThenInclude(tt => tt.Tag)
            .FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task<IEnumerable<TaskItem>> GetAllAsync(
        string? status = null,
        string? priority = null,
        string? tag = null,
        string? sortBy = null,
        bool isDescending = false,
        int pageNumber = 1,
        int pageSize = 10)
    {
        var query = _context.Tasks
            .Include(t => t.TaskTags)
            .ThenInclude(tt => tt.Tag)
            .AsQueryable();

        if (!string.IsNullOrEmpty(status) && Enum.TryParse<Models.TaskStatus>(status, true, out var statusEnum))
        {
            query = query.Where(t => t.Status == statusEnum);
        }

        if (!string.IsNullOrEmpty(priority) && Enum.TryParse<TaskPriority>(priority, true, out var priorityEnum))
        {
            query = query.Where(t => t.Priority == priorityEnum);
        }

        if (!string.IsNullOrEmpty(tag))
        {
            query = query.Where(t => t.TaskTags.Any(tt => tt.Tag.Name.ToLower() == tag.ToLower()));
        }

        if (!string.IsNullOrEmpty(sortBy))
        {
            if (sortBy.Equals("priority", StringComparison.OrdinalIgnoreCase))
            {
                query = isDescending ? query.OrderByDescending(t => t.Priority) : query.OrderBy(t => t.Priority);
            }
            else if (sortBy.Equals("date", StringComparison.OrdinalIgnoreCase))
            {
                query = isDescending ? query.OrderByDescending(t => t.CreatedAt) : query.OrderBy(t => t.CreatedAt);
            }
            else
            {
                query = query.OrderByDescending(t => t.CreatedAt);
            }
        }
        else
        {
            query = query.OrderByDescending(t => t.CreatedAt);
        }

        return await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
    }

    public async Task AddAsync(TaskItem task)
    {
        await _context.Tasks.AddAsync(task);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(TaskItem task)
    {
        _context.Tasks.Update(task);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var task = await _context.Tasks.FindAsync(id);
        if (task != null)
        {
            _context.Tasks.Remove(task);
            await _context.SaveChangesAsync();
        }
    }
}
