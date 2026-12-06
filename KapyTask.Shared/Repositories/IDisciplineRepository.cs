using KapyTask.Shared.Models;

namespace KapyTask.Shared.Repositories;

public interface IDisciplineRepository
{
    Task<List<DisciplineDto>> GetAllAsync();
}