using KapyTask.Database.Tables;
using SQLite;

namespace KapyTask.Database;

public partial class KapyTaskDatabase
{
    private TasksOperations _tasks;
    public TasksOperations Tasks => _tasks ??= new TasksOperations(this);
    
    public class TasksOperations(KapyTaskDatabase db) : BaseOperations(db)
    {
        public async Task<KTask?> GetTaskById(int id)
        {
            var db = await GetDb();
            var task = await db.Table<KTask>().Where(t => t.Id == id).FirstOrDefaultAsync();
            if (task != null)
            {
                task.Attachments = await db.Table<KAttachmentItem>()
                    .Where(a => a.TaskId == id)
                    .ToListAsync();
            }
            return task;
        }

        
        public async Task<List<KTask>> GetTasks()
        {
            var db = await GetDb();
            return await db.Table<KTask>().ToListAsync();
        }

        public async Task<List<KTask>> GetTasksWithDisciplineAndAttachments()
        {
            var db = await GetDb();
            var tasks = await db.Table<KTask>().ToListAsync();
            var disciplines = await db.Table<KDiscipline>().ToListAsync();
            var attachments = await db.Table<KAttachmentItem>().ToListAsync();
            
            return tasks
                .Join(disciplines, 
                    task => task.DisciplineId, 
                    discipline => discipline.Id,
                    (task, discipline) =>
                    {
                        task.Discipline = discipline;
                        return task;
                    })
                .GroupJoin(attachments, 
                    task => task.Id, 
                    attachment => attachment.TaskId,
                    (task, taskAttachments) =>
                    {
                        task.Attachments = taskAttachments.ToList(); 
                        return task;
                    })
                .ToList();
        }
        /// <summary>
        /// Create new task if id is 0, and updates table if not
        /// </summary>
        /// <param name="task">Task to insert or update</param>
        public async Task InsertTask(KTask task)
        {
            var db = await GetDb();
            
            if (task.Id == 0)
            {
                KTask taskWithCreatedAt = task;
                taskWithCreatedAt.CreatedAt = DateTime.Now;
                await db.InsertAsync(taskWithCreatedAt);
            }
            else 
                await db.UpdateAsync(task);
        }

        public async void DeleteTask(KTask task)
        {
            var db = await GetDb();
            await db.DeleteAsync(task);
        }
    }
}