using System.Diagnostics;
using KapyTask.Mobile.Database.Tables;
using KapyTask.Shared.Models;
using SQLite;

namespace KapyTask.Mobile.Database;

public partial class KapyTaskDatabase
{
    private AttachmentOperations _attachments;
    public AttachmentOperations Attachments => _attachments ??= new AttachmentOperations(this);

    public class AttachmentOperations(KapyTaskDatabase db) : BaseOperations(db)
    {
        public async Task<List<KAttachmentItem>> SetAttachmentsForTask(List<KAttachmentItem> attachments, int taskIdToLink)
        {
            var db = await GetDb();
            var conn = db.GetConnection();
            attachments ??= new List<KAttachmentItem>();

            List<KAttachmentItem> deletedItems;

            conn.BeginTransaction();
            try
            {
                var existing = conn.Table<KAttachmentItem>()
                    .Where(a => a.TaskId == taskIdToLink)
                    .ToList();
                var existingById = existing.ToDictionary(a => a.Id);

                // Удаляем всё, чего нет в присланном списке
                var keepIds = attachments.Where(a => a.Id != 0).Select(a => a.Id).ToHashSet();
                deletedItems = existing.Where(a => !keepIds.Contains(a.Id)).ToList();

                foreach (var item in deletedItems)
                {
                    Debug.WriteLine($"Deleting row in set method: {item.Name}");
                    conn.Delete(item);
                }

                // Обновляем существующие: имя всегда, путь только у веб-ссылок
                foreach (var a in attachments.Where(a => a.Id != 0 && existingById.ContainsKey(a.Id)))
                {
                    var row = existingById[a.Id];
                    var changed = false;

                    if (row.Name != a.Name) { row.Name = a.Name; changed = true; }
                    if (row.AttachmentType == AttachmentType.WebLink && row.Path != a.Path)
                    {
                        row.Path = a.Path;
                        changed = true;
                    }
                    if (changed) conn.Update(row);
                }

                // Вставляем новые (Id == 0)
                var toInsert = attachments.Where(a => a.Id == 0).ToList();
                foreach (var item in toInsert)
                {
                    Debug.WriteLine($"Inserting row in set method: {item.Path}");
                    item.TaskId = taskIdToLink;
                }

                if (toInsert.Count > 0)
                    conn.InsertAll(toInsert);

                conn.Commit();
            }
            catch
            {
                conn.Rollback();
                throw;
            }

            // Физические файлы удаляем только ПОСЛЕ коммита транзакции
            foreach (var item in deletedItems)
            {
                Debug.WriteLine($"Deleting file in set method: {item.Name}");
                DeleteLocalFileSafe(item.Path);
            }

            // Возвращаем актуальный список вложений задачи (с сгенерированными Id)
            return conn.Table<KAttachmentItem>()
                .Where(a => a.TaskId == taskIdToLink)
                .ToList();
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