using FileForge.Core.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace FileForge.infrastructure.Infrastructure.Services
{
    public sealed class FileStore : IFileStore
    {
        private readonly ISettings _settings;
        private readonly string _rootTemp;
        private readonly string _rootOutput;

        public FileStore(ISettings settings)
        {
            _settings = settings;
            _rootTemp = Path.Combine(Path.GetTempPath(), "FileForge", "work");
            _rootOutput = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "FileForge");
            Directory.CreateDirectory(_rootTemp);
            Directory.CreateDirectory(_rootOutput);
        }

        public async Task<IJobScope> CreateJobScopeAsync(string inputPath, string targetFormat, CancellationToken ct = default)
        {
            var jobId = ShortHash(inputPath + DateTime.UtcNow.Ticks);
            var work = Path.Combine(_rootTemp, jobId);
            Directory.CreateDirectory(work);

            // Copiamos el input dentro del scope para trabajar aislado
            var inputName = Path.GetFileName(inputPath);
            var localInput = Path.Combine(work, inputName);
            await CopyAsync(inputPath, localInput, ct);

            return new JobScope(work, localInput, _rootOutput, targetFormat, _settings);
        }

        private static async Task CopyAsync(string src, string dst, CancellationToken ct)
        {
            await using var from = File.Open(src, FileMode.Open, FileAccess.Read, FileShare.Read);
            await using var to = File.Open(dst, FileMode.Create, FileAccess.Write, FileShare.None);
            await from.CopyToAsync(to, ct);
        }

        private static string ShortHash(string s)
        {
            using var sha = SHA256.Create();
            var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(s));
            return Convert.ToHexString(bytes.AsSpan(0, 6)); // 12 hex chars
        }

        private sealed class JobScope : IJobScope
        {
            private readonly string _workDir;
            private readonly string _rootOutput;
            private readonly string _targetFormat;
            private readonly ISettings _settings;

            public string WorkDir { get; }
            public string InputPath { get; }

            public JobScope(string workDir, string inputPath, string rootOutput, string targetFormat, ISettings settings)
            {
                _workDir = workDir;
                _rootOutput = rootOutput;
                _targetFormat = targetFormat.ToLowerInvariant();
                _settings = settings;

                WorkDir = workDir;
                InputPath = inputPath;
            }

            public string SuggestOutputPath(string extensionOrName)
            {
                // Acepta ".png" o "salida.png"
                string file = extensionOrName.StartsWith('.') ?
                              Path.ChangeExtension(Path.GetFileName(InputPath), extensionOrName) :
                              extensionOrName;

                return Path.Combine(_workDir, file);
            }

            public string FinalizeOutput(string producedPath)
            {
                var outName = Path.GetFileName(producedPath);
                var dest = Path.Combine(_rootOutput, outName);

                if (!_settings.OverwriteExisting && File.Exists(dest))
                {
                    var name = Path.GetFileNameWithoutExtension(outName);
                    var ext = Path.GetExtension(outName);
                    var i = 1;
                    while (File.Exists(dest))
                    {
                        dest = Path.Combine(_rootOutput, $"{name} ({i++}){ext}");
                    }
                }

                File.Copy(producedPath, dest, overwrite: true);
                return dest;
            }

            public IReadOnlyList<string> FinalizeOutputs(IEnumerable<string> producedPaths) =>
                producedPaths.Select(FinalizeOutput).ToArray();

            public void Dispose() => TryDeleteDir();
            public ValueTask DisposeAsync() { TryDeleteDir(); return ValueTask.CompletedTask; }

            private void TryDeleteDir()
            {
                try { if (Directory.Exists(_workDir)) Directory.Delete(_workDir, recursive: true); }
                catch { /* no-op: no queremos romper el flujo por cleanup */ }
            }
        }
    }
}
