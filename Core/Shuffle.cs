namespace Core;

// algorithm 1 from pseudocode.md
public static class Shuffle
{
    // spreads each artist's songs out so the same artist rarely plays twice in a row
    // O(n log n), from the sort
    public static List<Track> Smart(IEnumerable<Track> tracks, Random random)
    {
        var placed = new List<(double Position, Track Track)>();

        foreach (var artist in tracks.GroupBy(t => t.Artist))
        {
            var songs = artist.ToList();
            FisherYates(songs, random);

            // about 1/n apart, from a random start
            var n = songs.Count;
            var start = random.NextDouble() / n;
            for (var k = 0; k < n; k++)
            {
                // up to 1/10 of the gap either way, so it isn't perfectly regular
                var jitter = (random.NextDouble() * 2 - 1) * 0.1 / n;
                placed.Add((start + (double)k / n + jitter, songs[k]));
            }
        }

        return placed.OrderBy(p => p.Position).Select(p => p.Track).ToList();
    }

    // every order equally likely, O(n)
    public static void FisherYates<T>(IList<T> list, Random random)
    {
        for (var i = list.Count - 1; i > 0; i--)
        {
            // j can be i, so an item can stay put
            var j = random.Next(i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }
    }

    // not used, kept for the comparison in the thesis (3.4.1): the artist with the most songs left goes next,
    // unless it just played. Always the fewest repeats possible, O(n log a), but the biggest artist then opens
    // every queue (100% of shuffles against 22% for a uniform one, Bench/results/shuffle-repeats-with-greedy.csv)
    // public static List<Track> Greedy(IEnumerable<Track> tracks, Random random)
    // {
    //     // most songs left first; ties broken by a random number, drawn again each time an artist goes back
    //     var heap = new PriorityQueue<Stack<Track>, (int Left, double Tie)>(
    //         Comparer<(int Left, double Tie)>.Create((a, b) => a.Left != b.Left ? b.Left.CompareTo(a.Left) : a.Tie.CompareTo(b.Tie)));
    //     foreach (var artist in tracks.GroupBy(t => t.Artist))
    //     {
    //         var songs = artist.ToList();
    //         FisherYates(songs, random);
    //         heap.Enqueue(new Stack<Track>(songs), (songs.Count, random.NextDouble()));
    //     }
    //
    //     var result = new List<Track>();
    //     Stack<Track>? last = null;
    //     while (heap.TryDequeue(out var artist, out _))
    //     {
    //         // the biggest artist just played: the next one goes instead, unless there is none
    //         if (artist == last && heap.TryDequeue(out var other, out _))
    //         {
    //             heap.Enqueue(artist, (artist.Count, random.NextDouble()));
    //             artist = other;
    //         }
    //         result.Add(artist.Pop());
    //         if (artist.Count > 0)
    //             heap.Enqueue(artist, (artist.Count, random.NextDouble()));
    //         last = artist;
    //     }
    //     return result;
    // }
}
