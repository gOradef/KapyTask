using KapyTask.Mobile.Database.Mappers;
using KapyTask.Shared.Models;
using KapyTask.Shared.Repositories;

namespace KapyTask.Mobile.Database.Repositories;

public class SqliteTaskRepository(KapyTaskDatabase db) : ITaskRepository
{
    public async Task<List<TaskDto>> GetAllAsync()
    {
        var items = await db.Tasks.GetTasksWithDisciplineAndAttachments();
        return items.Select(t => t.ToDto()).ToList();
    }

    public async Task<TaskDto?> GetByIdAsync(int id)
    {
        var item = await db.Tasks.GetTaskById(id);
        return item?.ToDto();
    }

    public async Task<TaskDto> SaveAsync(TaskDto dto)
    {
        var entity = dto.ToEntity();
        await db.Tasks.InsertTask(entity);
        return entity.ToDto();
    }

}