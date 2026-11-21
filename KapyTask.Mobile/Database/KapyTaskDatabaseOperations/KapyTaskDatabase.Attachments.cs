using System.Collections.ObjectModel;
using System.Diagnostics;
using KapyTask.Database.Tables;
using SQLite;

namespace KapyTask.Database;

public partial class KapyTaskDatabase
{
    private AttachmentOperations _attachments;
    public AttachmentOperations Attachments => _attachments ??= new AttachmentOperations(this);
    
    public class AttachmentOperations(KapyTaskDatabase db) : BaseOperations(db)
    {
        /// <summary>
        /// Simply inserts attachment to table
        /// </summary>
        /// <param name="attachment">Attachment to insert or update</param>
        public async Task InsertAttachment(KAttachmentItem attachment)
        {
            var db = await GetDb();
            await db.InsertAsync(attachment);
        }
        public async Task SetAttachmentsForTask(ObservableCollection<KAttachmentItem> attachments, KTask taskTo)
        {
            if (taskTo is null)
                return;

            var db = await GetDb();
            var conn = db.GetConnection();
            attachments ??= new ObservableCollection<KAttachmentItem>();

            List<KAttachmentItem> deletedItems;

            conn.BeginTransaction();
            try
            {
                var keepIds = attachments.Where(a => a.Id != 0).Select(a => a.Id).ToHashSet();
                deletedItems = conn.Table<KAttachmentItem>()
                    .Where(a => a.TaskId == taskTo.Id && !keepIds.Contains(a.Id))
                    .ToList();

                foreach (var item in deletedItems)
                {
                    Debug.WriteLine($"Deleting row in set method: {item.Name}");
                    conn.Delete(item);
                }

                var toInsert = attachments.Where(a => a.Id == 0).ToList();
                foreach (var item in toInsert)
                {
                    
                    Debug.WriteLine($"Inserting row in set method: {item.Path}");
                    item.TaskId = taskTo.Id;
                }

                if (toInsert.Count > 0)
                {
                    Debug.WriteLine($"Inserting ALL row in set method: {toInsert.Select(a => a.Name)}");
                    conn.InsertAll(toInsert);
                }

                conn.Commit();
            }
            catch
            {
                conn.Rollback();
                throw;
            }

            // Delete physical files only AFTER the database transaction commits
            foreach (var item in deletedItems)
            {
                Debug.WriteLine($"Deleting file in set method: {item.Name}");
                DeleteLocalFileSafe(item.Path);
            }
        }

        private static void DeleteLocalFileSafe(string? filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                return;

            try
            {
                var isAppOwnedFile =
                    filePath.StartsWith(FileSystem.AppDataDirectory, StringComparison.OrdinalIgnoreCase) ||
                    filePath.StartsWith(FileSystem.CacheDirectory, StringComparison.OrdinalIgnoreCase);

                if (isAppOwnedFile && File.Exists(filePath))
                {
                    File.Delete(filePath);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Failed to delete attachment file '{filePath}': {ex}");
            }
        }



        public async Task DeleteAttachment(KAttachmentItem attachment)
        {
            var db = await GetDb();
            await db.DeleteAsync(attachment);
        }
    }
}