using Bench;
using BenchmarkDotNet.Running;

// dotnet run -c Release --project Bench -- simulate [out dir]    shuffle repeats, writes a csv
// dotnet run -c Release --project Bench -- --filter '*'          timing benchmarks (BenchmarkDotNet)
if (args.Length > 0 && args[0] == "simulate")
{
    Simulate.Run(args.Length > 1 ? args[1] : Path.Combine("Bench", "results"));
    return;
}

BenchmarkSwitcher.FromAssembly(typeof(SearchBench).Assembly).Run(args);
