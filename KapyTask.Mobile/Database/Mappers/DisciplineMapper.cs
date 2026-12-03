using KapyTask.Mobile.Database.Tables;
using KapyTask.Shared.Models;

namespace KapyTask.Mobile.Database.Mappers;

public static class DisciplineMapper
{
    public static DisciplineDto ToDto(this KDiscipline entity) => new()
    {
        Id = entity.Id,
        Name = entity.Name,
        ColorHexValue = entity.ColorHexValue
    };

    public static KDiscipline ToEntity(this DisciplineDto dto) => new()
    {
        Id = dto.Id,
        Name = dto.Name,
        ColorHexValue = dto.ColorHexValue
    };
}