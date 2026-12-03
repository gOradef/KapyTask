namespace KapyTask.Shared.Models;

public class DisciplineDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? ColorHexValue { get; set; }

    public string EffectiveColorHex => string.IsNullOrWhiteSpace(ColorHexValue) ? "#808080" : ColorHexValue;
}