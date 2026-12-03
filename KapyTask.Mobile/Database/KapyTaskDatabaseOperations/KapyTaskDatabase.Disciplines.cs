using KapyTask.Mobile.Database.Tables;
using SQLite;

namespace KapyTask.Mobile.Database;

public partial class KapyTaskDatabase
{
    private DisciplineOperations? _disciplines;
    public DisciplineOperations Disciplines => _disciplines ??= new DisciplineOperations(this);

    public class DisciplineOperations(KapyTaskDatabase db) : BaseOperations(db)
    {
        private List<KDiscipline>? _cache;

        public async Task<List<KDiscipline>> GetDisciplines(bool forceRefresh = false)
        {
            if (!forceRefresh && _cache is not null)
                return _cache;

            var db = await GetDb();
            _cache = (await db.Table<KDiscipline>().ToListAsync())
                .OrderBy(d => d.Name)
                .ToList();

            return _cache;
        }

        /// <summary>
        /// Insert discipline to db, but NOT UPDATE ANY. For update purpose use <see cref="UpdateDiscipline"/>
        /// </summary>
        /// <exception cref="ArgumentException">If exists in db.</exception>
        public async Task InsertDiscipline(KDiscipline item)
        {
            var db = await GetDb();
            var disciplines = await GetDisciplines();
            if (disciplines.Any(d => d.Id == item.Id || string.Equals(d.Name, item.Name, StringComparison.OrdinalIgnoreCase)))
            {
                throw new ArgumentException("Дисциплина уже добавлена.");
            }

            await db.InsertAsync(item, typeof(KDiscipline));
            _cache = null;
        }

        /// <summary>
        /// Update discipline in db.
        /// </summary>
        /// <exception cref="ArgumentException">If doesn't exist in db.</exception>
        public async Task UpdateDiscipline(KDiscipline item)
        {
            var db = await GetDb();
            var disciplines = await GetDisciplines();
            if (disciplines.Exists(a => a.Id == item.Id))
            {
                await db.UpdateAsync(item, typeof(KDiscipline));
                _cache = null;
                return;
            }

            throw new ArgumentException("Дисциплины нет в базе данных. Обновление невозможно.");
        }

        public async Task DeleteDiscipline(KDiscipline item)
        {
            var db = await GetDb();
            await db.DeleteAsync(item);
            _cache = null;
        }
    }
}
