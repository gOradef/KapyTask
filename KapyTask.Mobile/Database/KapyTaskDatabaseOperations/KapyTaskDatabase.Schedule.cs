// KapyTaskDatabase.Schedule.cs - Schedule operations file

using KapyTask.Mobile.Database.Tables;
using SQLite;

namespace KapyTask.Mobile.Database;

public partial class KapyTaskDatabase
{
    private ScheduleOperations? _schedule;
    public ScheduleOperations Schedule => _schedule ??= new ScheduleOperations(this);

    public class ScheduleOperations(KapyTaskDatabase db) : BaseOperations(db)
    {
        private List<KSchedule>? _cache;

        /// <summary>
        /// Get schedule of user 
        /// </summary>
        /// <returns>Schedule list for odd and even week</returns>
        public async Task<List<KSchedule>> GetSchedule(bool forceRefresh = false)
        {
            if (!forceRefresh && _cache is not null)
                return _cache;

            var db = await GetDb();
            _cache = await db.Table<KSchedule>().ToListAsync();
            return _cache;
        }
        
        /// <summary>
        /// Get schedule for a specific day
        /// </summary>
        public async Task<List<KSchedule>> GetScheduleForDay(KDayOfWeek day)
        {
            var schedule = await GetSchedule();
            return schedule
                .Where(s => s.DayOfWeek == day)
                .ToList();
        }
        
        /// <summary>
        /// Get schedule
        /// </summary>
        public async Task<List<KSchedule>> GetScheduleForWeek(bool isOddWeek)
        {
            var schedule = await GetSchedule();
            return schedule
                .Where(s => s.IsEvenWeek == isOddWeek)
                .ToList();
        }
    
        /// <summary>
        /// Updates schedule of user
        /// </summary>
        /// <param name="scheduleNew"></param>
        // public async Task UpdateSchedule(KSchedule scheduleNew)
        // {
        //     var db = await GetDb();
        //     await db.UpdateAsync(scheduleNew);
        //     _cache = null;
        // }
        
        /// <summary>
        /// Insert new schedule item
        /// </summary>
        /// <remarks> Straight insert </remarks>
        public async Task InsertSchedule(KSchedule scheduleItem)
        {
            var db = await GetDb();
            await db.InsertAsync(scheduleItem);
            _cache = null;
        }
        
        /// <summary>
        /// Delete schedule item
        /// </summary>
        public async Task DeleteSchedule(KSchedule scheduleItem)
        {
            var db = await GetDb();
            await db.DeleteAsync(scheduleItem);
            _cache = null;
        }
    }
}
