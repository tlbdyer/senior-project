using BenchmarkDotNet.Attributes;
using Core;

namespace Bench;

// NFR1: one search, i.e. one key press, has to finish in under 100 ms for 10,000 songs
[MemoryDiagnoser]
public class SearchBench
{
    [Params(1_000, 10_000, 50_000)]
    public int Songs;

    [ParamsAllValues]
    public QueryKind Kind;

    List<Track> tracks = [];
    List<Searchable> prepared = [];
    string query = "";

    [GlobalSetup]
    public void Setup()
    {
        // through Library, so the songs are in the order the player searches them
        tracks = new Library(LibraryGen.Make(Songs, seed: 1)).Tracks;
        prepared = FuzzySearch.Prepare(tracks);
        query = Queries.For(Kind, tracks, seed: 2);
    }

    // how the player searched before: every track lower-cased again on every key press
    [Benchmark(Baseline = true)]
    public int EveryKeyPress() => FuzzySearch.Search(query, tracks).Count;

    // how it searches now: the text prepared once when the library loads
    [Benchmark]
    public int PreparedOnce() => FuzzySearch.Search(query, prepared).Count;
}
