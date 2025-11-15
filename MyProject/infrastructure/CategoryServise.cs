using Application.Interfaces;
using Infrastructure.Database;
using MyProject.Entity;
using Dapper;

namespace Application.Services;

public class CategoryService : ICategoryService
{
    private readonly DbContext _context;

    public CategoryService(DbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Category>> GetAllAsync()
    {
        using var conn = _context.CreateConnection();
        return await conn.QueryAsync<Category>("SELECT id, name, description FROM categories ORDER BY id");
    }

    public async Task<Category?> GetByIdAsync(int id)
    {
        using var conn = _context.CreateConnection();
        return await conn.QuerySingleOrDefaultAsync<Category>("SELECT id, name, description FROM categories WHERE id = @Id", new { Id = id });
    }

    public async Task<int> CreateAsync(Category category)
    {
        using var conn = _context.CreateConnection();
        var sql = @"INSERT INTO categories (name, description) VALUES (@Name, @Description) RETURNING id";
        return await conn.QuerySingleAsync<int>(sql, new { category.Name, category.Description });
    }

    public async Task<int> UpdateAsync(int id, Category category)
    {
        using var conn = _context.CreateConnection();
        var sql = @"UPDATE categories SET name = @Name, description = @Description WHERE id = @Id";
        return await conn.ExecuteAsync(sql, new { Name = category.Name, Description = category.Description, Id = id });
    }

    public async Task<int> DeleteAsync(int id)
    {
        using var conn = _context.CreateConnection();
        return await conn.ExecuteAsync("DELETE FROM categories WHERE id = @Id", new { Id = id });
    }
}