using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Sorted.Application.Interfaces;
using Sorted.Core.Interfaces;

namespace Sorted.Application.Services
{
    public class ExportService : IExportService
    {
        private readonly ISqlGenerator _sqlGenerator;

        public ExportService()
        {
            // Default constructor setup
            _sqlGenerator = new SqlGenerator();
        }

        public ExportService(ISqlGenerator sqlGenerator)
        {
            _sqlGenerator = sqlGenerator;
        }

        public Task ExportToSqlAsync(string outputPath, string content)
        {
            return ExportToSqlAsync(outputPath, content, null, System.Threading.CancellationToken.None);
        }

        public async Task ExportToSqlAsync(string outputPath, string content, IProgress<int> progress, System.Threading.CancellationToken ct)
        {
            if (string.IsNullOrEmpty(outputPath)) throw new ArgumentNullException(nameof(outputPath));

            // Ensure directory exists
            var dir = Path.GetDirectoryName(outputPath);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }

            // Write in chunks to allow cancellation and progress
            const int ChunkSize = 4096; // 4KB chunks
            
            using (var writer = new StreamWriter(outputPath, false, System.Text.Encoding.UTF8))
            {
                if (string.IsNullOrEmpty(content)) return;

                int totalLength = content.Length;
                int processed = 0;

                while (processed < totalLength)
                {
                    ct.ThrowIfCancellationRequested();

                    int remaining = totalLength - processed;
                    int currentChunk = Math.Min(remaining, ChunkSize);
                    
                    // We have to take a substring or use char buffer. Substring is easiest but allocates.
                    // Ideally we'd stream the generator but for now we have a string.
                    // For massive strings, substring is bad. 
                    // Let's just WriteAsync the whole thing? No, that blocks cancellation for the duration.
                    // We can use WriteAsync(char[], int, int).
                    // Converting string to large char array is also memory heavy.
                    // But 'content' is already a string in memory.
                    // 'content.ToCharArray' copies.
                    // Just writing substrings is okay-ish if we assume < 100MB strings, but for SQL dumps it might be huge.
                    // Actually, StreamWriter.WriteAsync(string) is usually fine. 
                    // To support cancellation nicely for large files, we can just write chunks.
                    
                    string chunk = content.Substring(processed, currentChunk); 
                    await writer.WriteAsync(chunk);
                    
                    processed += currentChunk;
                    
                    // Report progress
                    if (progress != null)
                    {
                        // Don't report too often
                        if (processed % (ChunkSize * 10) == 0 || processed == totalLength)
                        {
                            progress.Report((int)((float)processed / totalLength * 100));
                        }
                    }
                }
            }
            progress?.Report(100);
        }

        public Task ExportToSqlAsync(string outputPath, string content, Progress<int> progress, CancellationToken token)
        {
            throw new NotImplementedException();
        }
    }
}
