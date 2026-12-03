using KapyTask.Mobile.Database.Tables;
using KapyTask.Shared.Models;

namespace KapyTask.Mobile.Database;

public partial class KapyTaskDatabase
{

    public class ArchivedTasksOperations(KapyTaskDatabase db) : BaseOperations(db)
    {
        public async Task<List<ArchivedKTask>> GetArchivedTasks()
        {
            var db = await GetDb();
            return await db.Table<ArchivedKTask>().ToListAsync();
        }

        public async Task<List<ArchivedKTask>> GetArchivedTasksWithDisciplineProperty()
        {
            var db = await GetDb();
            var tasks = await db.Table<ArchivedKTask>().ToListAsync();
            var disciplines = await db.Table<KDiscipline>().ToListAsync();
            return tasks.Join(disciplines, task => task.DisciplineId, discipline => discipline.Id,
                (task, discipline) =>
                {
                    task.Discipline = discipline;
                    return task;
                }).ToList();
        }
        
        /// <summary>
        /// Create new task if id is 0, and updates table if not
        /// </summary>
        /// <param name="task">Task to insert or update</param>
        public async Task InsertArchivedTask(ArchivedKTask task)
        {
            var db = await GetDb();
            
            if (task.Id == 0)
                await db.InsertAsync(task);
            else 
                await db.UpdateAsync(task);
        }

        public async void DeleteArchivedTask(ArchivedKTask task)
        {
            var db = await GetDb();
            await db.DeleteAsync(task);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="task">Uses KTASK!</param>
        public async Task ArchiveTask(KTask task)
        {
            var db = await GetDb();
            var archivedTask = new ArchivedKTask(task);
            await db.InsertAsync(archivedTask);
            await db.DeleteAsync(task);
        }

        public async Task<int> ClearWholeArchive()
        {
            var db = await GetDb();
            var archivedTasks = await db.Table<ArchivedKTask>().ToListAsync();

            if (archivedTasks.Count > 0)
            {
                var archivedTaskIds = archivedTasks.Select(a => a.Id).ToList();

                var attachmentsToDelete = await db.Table<KAttachmentItem>()
                    .Where(t => archivedTaskIds.Contains(t.TaskId))
                    .ToListAsync();

                foreach (var attachment in attachmentsToDelete)
                {
                    // Clean up local files from disk if it's a file attachment
                    if (attachment.AttachmentType == AttachmentType.File &&
                        !string.IsNullOrWhiteSpace(attachment.Path) &&
                        attachment.Path.StartsWith(FileSystem.AppDataDirectory, StringComparison.OrdinalIgnoreCase) &&
                        File.Exists(attachment.Path))
                    {
                        try
                        {
                            File.Delete(attachment.Path);
                        }
                        catch (Exception ex)
                        {
                            System.Diagnostics.Debug.WriteLine($"Failed to delete file {attachment.Path}: {ex.Message}");
                        }
                    }

                    await db.DeleteAsync(attachment);
                }
            }

            return await db.DeleteAllAsync<ArchivedKTask>();
        }

    }

    private ArchivedTasksOperations _archivedTasks;
    public ArchivedTasksOperations ArchivedTasks => _archivedTasks ??= new ArchivedTasksOperations(this);
}