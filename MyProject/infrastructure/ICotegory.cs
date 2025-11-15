using MyProject.Entity;

namespace Application.Interfaces;

public interface ICategoryService
{
    Task<IEnumerable<Category>> GetAllAsync();
    Task<Category?> GetByIdAsync(int id);
    Task<int> CreateAsync(Category category);
    Task<int> UpdateAsync(int id, Category category);
    Task<int> DeleteAsync(int id);
}