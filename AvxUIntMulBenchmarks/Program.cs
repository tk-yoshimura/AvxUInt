extern alias Sandbox;

using System.Runtime.Intrinsics.X86;
using AvxUIntMulBenchmarks;
using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Running;
using Radix2Checks = Sandbox::AvxUIntMulSandbox.Radix2Checks;

if (args is ["--report", .. string[] inputs]) {
    return BenchmarkMarkdownReport.Run(inputs);
}

if (!Avx2.IsSupported || !Lzcnt.IsSupported) {
    Console.Error.WriteLine("The baseline requires AVX2 and LZCNT.");
    return 2;
}

if (args is ["--verify-api"]) {
    TrialApiChecks.Verify();
    return 0;
}

if (args is ["--verify-r2"]) {
    Radix2Checks.Verify();
    return 0;
}

var config = DefaultConfig.Instance
    .WithArtifactsPath(Path.Combine(AppContext.BaseDirectory, "BenchmarkDotNet.Artifacts"));
var summaries = BenchmarkSwitcher.FromAssembly(typeof(Program).Assembly).Run(args, config);
return summaries.Any(summary => summary.HasCriticalValidationErrors ||
    summary.Reports.Any(report => !report.Success || report.ResultStatistics is null)) ? 1 : 0;
