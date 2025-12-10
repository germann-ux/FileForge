using FileForge.src.FileForge.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileForge.src.FileForge.Core.Abstractions
{
    public sealed class ConversionOrchestrator : IConversionOrchestrator
    {
        private readonly IEnumerable<IConversionProcess> _processes;
        private readonly IFileStore _store;       // Infrastructure
        private readonly IFormatProbe _probe;     // Utils (lee magic numbers, no extensiones)

        public ConversionOrchestrator(IEnumerable<IConversionProcess> processes, IFileStore store, IFormatProbe probe)
        { _processes = processes; _store = store; _probe = probe; }

        public async Task<ConversionResult> RunAsync(ConversionRequest req, CancellationToken ct = default)
        {
            var src = _probe.DetectFormat(req.InputPath);
            var proc = _processes.FirstOrDefault(p => p.CanHandle(src, req.TargetFormat));
            if (proc is null) return new(false, null, "UnsupportedFormat", $"{src} → {req.TargetFormat}");

            using var scope = await _store.CreateJobScopeAsync(req.InputPath, req.TargetFormat, ct);
            var res = await proc.ConvertAsync(req with { InputPath = scope.InputPath }, ct);
            return res.Success ? res with { OutputPath = scope.FinalizeOutput(res.OutputPath!) } : res;
        }
    }
}
