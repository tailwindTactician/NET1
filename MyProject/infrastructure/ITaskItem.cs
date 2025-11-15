using MyProject.Entity;

namespace Application.Interfaces;

public interface ITaskService
{
    Task<IEnumerable<TaskItem>> GetAllAsync();
    Task<TaskItem?> GetByIdAsync(int id);
    Task<int> CreateAsync(TaskItem item);
    Task<int> UpdateAsync(int id, TaskItem item);
    Task<int> DeleteAsync(int id);
    Task<IEnumerable<TaskItem>> GetByCategoryAsync(int categoryId);
}