namespace KapyTask.Mobile.Database;

/// <summary>
/// Basic System.DayOfWeek but monday as 1st element
/// </summary>
public enum KDayOfWeek
{
    [System.ComponentModel.Description("Понедельник")]
    Monday = 0,
    
    [System.ComponentModel.Description("Вторник")]
    Tuesday = 1,
    
    [System.ComponentModel.Description("Среда")]
    Wednesday = 2,
    
    [System.ComponentModel.Description("Четверг")]
    Thursday = 3,
    
    [System.ComponentModel.Description("Пятница")]
    Friday = 4,
    
    [System.ComponentModel.Description("Суббота")]
    Saturday = 5,
    
    [System.ComponentModel.Description("Воскресенье")]
    Sunday = 6,
}
public static class KDayOfWeekExtensions
{
    public static DayOfWeek ToSystemDayOfWeek(this KDayOfWeek kDay)
    {
        return kDay switch
        {
            KDayOfWeek.Monday => DayOfWeek.Monday,
            KDayOfWeek.Tuesday => DayOfWeek.Tuesday,
            KDayOfWeek.Wednesday => DayOfWeek.Wednesday,
            KDayOfWeek.Thursday => DayOfWeek.Thursday,
            KDayOfWeek.Friday => DayOfWeek.Friday,
            KDayOfWeek.Saturday => DayOfWeek.Saturday,
            KDayOfWeek.Sunday => DayOfWeek.Sunday,
            _ => DayOfWeek.Monday
        };
    }
}