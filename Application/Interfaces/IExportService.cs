using System;
using System.Threading.Tasks;
using Sorted.Core.Interfaces;

namespace Sorted.Application.Interfaces
{
    public interface IExportService
    {
        Task ExportToSqlAsync(string outputPath, string content, Progress<int> progress, System.Threading.CancellationToken token);
        // Additional export methods
    }
}
