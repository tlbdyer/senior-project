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
    string query = "";

    [GlobalSetup]
    public void Setup()
    {
        // through Library, so the songs are in the order the player searches them
        tracks = new Library(LibraryGen.Make(Songs, seed: 1)).Tracks;
        query = Queries.For(Kind, tracks, seed: 2);
    }

    [Benchmark]
    public int Search() => FuzzySearch.Search(query, tracks).Count;
}
