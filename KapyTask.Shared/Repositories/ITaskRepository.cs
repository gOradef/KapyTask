using KapyTask.Shared.Models;

namespace KapyTask.Shared.Repositories;

public interface ITaskRepository
{
    Task<List<TaskDto>> GetAllAsync();
    Task<TaskDto?> GetByIdAsync(int id);
    Task<TaskDto> SaveAsync(TaskDto task);
}