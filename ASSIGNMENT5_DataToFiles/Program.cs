using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Diagnostics;

namespace FileWriterDemo
{
    class Program
    {
        // Each file = 10 MB, block size = 50 KB
        static readonly int FileSizeBytes = 10 * 1024 * 1024;  // 10 MB
        static readonly int BlockSizeBytes = 50 * 1024;        // 50 KB
        static readonly int FileCount = 100;                   // Total files to create
        static readonly string FolderPath = "OutputFiles";     // Folder to save files

        static async Task Main()
        {
            // Ensure the output folder exists
            if (!Directory.Exists(FolderPath))
                Directory.CreateDirectory(FolderPath);

            Console.WriteLine("===== SINGLE THREAD EXECUTION =====");
            var singleThreadTime = await RunSingleThreadAsync();
            Console.WriteLine($"Total time (Single Thread): {singleThreadTime.TotalSeconds:F2} seconds\n");

            Console.WriteLine("===== MULTI THREAD (ASYNC/TASK) EXECUTION =====");
            var multiThreadTime = await RunMultiThreadAsync();
            Console.WriteLine($"Total time (Multi Thread): {multiThreadTime.TotalSeconds:F2} seconds\n");

            Console.WriteLine("✅ Program completed. Press any key to exit.");
            Console.ReadKey();
        }

        // ------------------ SINGLE THREAD VERSION ------------------
        static async Task<TimeSpan> RunSingleThreadAsync()
        {
            Stopwatch sw = Stopwatch.StartNew();

            for (int i = 1; i <= FileCount; i++)
            {
                string fileName = Path.Combine(FolderPath, $"File_{i}.bin");
                await WriteFileAsync(fileName); // Write one file at a time
                Console.WriteLine($"{Path.GetFileName(fileName)} Writing Completed");
            }

            sw.Stop();
            return sw.Elapsed;
        }

        // ------------------ MULTI THREAD VERSION ------------------
        static async Task<TimeSpan> RunMultiThreadAsync()
        {
            Stopwatch sw = Stopwatch.StartNew();

            // List of tasks for writing files in parallel
            Task[] tasks = new Task[FileCount];

            for (int i = 1; i <= FileCount; i++)
            {
                string fileName = Path.Combine(FolderPath, $"File_{i}.bin");
                tasks[i - 1] = Task.Run(async () =>
                {
                    await WriteFileAsync(fileName);
                    Console.WriteLine($"{Path.GetFileName(fileName)} Writing Completed");
                });
            }

            await Task.WhenAll(tasks); // Wait for all files to finish writing

            sw.Stop();
            return sw.Elapsed;
        }

        // ------------------ FILE WRITING LOGIC ------------------
        static async Task WriteFileAsync(string filePath)
        {
            // Generate random binary data block of 50 KB
            byte[] buffer = new byte[BlockSizeBytes];
            new Random().NextBytes(buffer);

            using (FileStream fs = new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.None, BlockSizeBytes, useAsync: true))
            {
                int blocksToWrite = FileSizeBytes / BlockSizeBytes;

                for (int i = 0; i < blocksToWrite; i++)
                {
                    await fs.WriteAsync(buffer, 0, buffer.Length); // Write 50 KB chunk
                }

                await fs.FlushAsync(); // Ensure data is saved to disk
            }
        }
    }
}
