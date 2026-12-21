using Infrastructure.Data;
using Infrastructure.Storage;
using Microsoft.EntityFrameworkCore;
using Quartz;

namespace Infrastructure.BackgroundJobs;

// Удаляет файлы старше суток, для которых нет записи в БД
[DisallowConcurrentExecution]
public class CleanupFilesJob(ApplicationDbContext db, FileStorage storage) : IJob
{
    public async Task Execute(IJobExecutionContext context)
    {
        if (!Directory.Exists(storage.Folder))
            return;

        var used = (await db.Attachments.Select(a => a.StorageKey).ToListAsync(context.CancellationToken)).ToHashSet();

        foreach (var path in Directory.GetFiles(storage.Folder))
        {
            if (!used.Contains(Path.GetFileName(path)) && File.GetLastWriteTimeUtc(path) < DateTime.UtcNow.AddDays(-1))
                File.Delete(path);
        }
    }
}
