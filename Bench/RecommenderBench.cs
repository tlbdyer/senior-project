using BenchmarkDotNet.Attributes;
using Core;

namespace Bench;

// one autoplay pick: a pass over the whole library, keeping the best 5
[MemoryDiagnoser]
public class RecommenderBench
{
    const int Plays = 5_000;

    [Params(1_000, 10_000, 50_000)]
    public int Songs;

    Library library = new([]);
    Recommender recommender = new(new History());
    Track last = null!;
    Random random = new();

    [GlobalSetup]
    public void Setup()
    {
        library = new Library(LibraryGen.Make(Songs, seed: 1));
        var tracks = library.Tracks;
        var history = new History();
        var listen = new Random(4);

        // mostly albums played in order, sometimes a jump, sometimes a skip, so the counts look like real listening
        var i = listen.Next(tracks.Count);
        for (var play = 0; play < Plays; play++)
        {
            history.Record(tracks[i].Id, finished: listen.NextDouble() > 0.2);
            i = listen.NextDouble() < 0.8 && i + 1 < tracks.Count ? i + 1 : listen.Next(tracks.Count);
        }

        recommender = new Recommender(history);
        last = tracks[i];
        random = new Random(5);
    }

    [Benchmark]
    public Track? Recommend() => recommender.Recommend(last, library, random);
}
