using Application.Interfaces;
using Infrastructure.Database;
using MyProject.Entity;
using Dapper;

namespace Application.Services;

public class TaskService : ITaskService
{
    private readonly DbContext _context;

    public TaskService(DbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<TaskItem>> GetAllAsync()
    {
        using var conn = _context.CreateConnection();
        return await conn.QueryAsync<TaskItem>("SELECT id, title, description, iscompleted AS IsCompleted, createdat AS CreatedAt, categoryid AS CategoryId FROM taskitems ORDER BY id");
    }

    public async Task<TaskItem?> GetByIdAsync(int id)
    {
        using var conn = _context.CreateConnection();
        return await conn.QuerySingleOrDefaultAsync<TaskItem>("SELECT id, title, description, iscompleted AS IsCompleted, createdat AS CreatedAt, categoryid AS CategoryId FROM taskitems WHERE id = @Id", new { Id = id });
    }

    public async Task<int> CreateAsync(TaskItem item)
    {
        using var conn = _context.CreateConnection();
        var sql = @"INSERT INTO taskitems (title, description, iscompleted, createdat, categoryid) 
                    VALUES (@Title, @Description, @IsCompleted, @CreatedAt, @CategoryId) RETURNING id";
        if (item.CreatedAt == default) item.CreatedAt = DateTime.UtcNow;
        return await conn.QuerySingleAsync<int>(sql, new { item.Title, item.Description, item.IsCompleted, item.CreatedAt, item.CategoryId });
    }

    public async Task<int> UpdateAsync(int id, TaskItem item)
    {
        using var conn = _context.CreateConnection();
        var sql = @"UPDATE taskitems SET title = @Title, description = @Description, iscompleted = @IsCompleted, categoryid = @CategoryId WHERE id = @Id";
        return await conn.ExecuteAsync(sql, new { Title = item.Title, Description = item.Description, IsCompleted = item.IsCompleted, CategoryId = item.CategoryId, Id = id });
    }

    public async Task<int> DeleteAsync(int id)
    {
        using var conn = _context.CreateConnection();
        return await conn.ExecuteAsync("DELETE FROM taskitems WHERE id = @Id", new { Id = id });
    }

    public async Task<IEnumerable<TaskItem>> GetByCategoryAsync(int categoryId)
    {
        using var conn = _context.CreateConnection();
        return await conn.QueryAsync<TaskItem>("SELECT id, title, description, iscompleted AS IsCompleted, createdat AS CreatedAt, categoryid AS CategoryId FROM taskitems WHERE categoryid = @CategoryId ORDER BY id", new { CategoryId = categoryId });
    }
}
