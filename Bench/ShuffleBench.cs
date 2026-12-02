using BenchmarkDotNet.Attributes;
using Core;

namespace Bench;

// how much the smart shuffle's sort costs over a plain Fisher-Yates
[MemoryDiagnoser]
public class ShuffleBench
{
    [Params(100, 1_000, 10_000)]
    public int Songs;

    List<Track> tracks = [];
    Random random = new();

    [GlobalSetup]
    public void Setup()
    {
        tracks = LibraryGen.Make(Songs, seed: 1);
        random = new Random(3);
    }

    // on a copy, like the queue does, so both pay for one list
    [Benchmark(Baseline = true)]
    public List<Track> FisherYates()
    {
        var copy = tracks.ToList();
        Shuffle.FisherYates(copy, random);
        return copy;
    }

    [Benchmark]
    public List<Track> Smart() => Shuffle.Smart(tracks, random);
}
