using System.Globalization;
using Core;

namespace Bench;

// how often the same artist plays twice in a row, averaged over many shuffles
// the thesis's shuffle numbers come from here
public static class Simulate
{
    const int Runs = 10_000;

    static readonly (string Name, int[] Songs)[] Scenarios =
    [
        ("4 artists, 5 songs each", [5, 5, 5, 5]),
        ("882 songs, 50 artists (Zipf)", LibraryGen.ZipfCounts(50, 882)),
        ("20 songs, one artist has 10", [10, 4, 3, 3]),
    ];

    static readonly (string Name, Func<List<Track>, Random, List<Track>> Shuffle)[] Shuffles =
    [
        ("Fisher-Yates", (tracks, random) =>
        {
            var copy = tracks.ToList();
            Shuffle.FisherYates(copy, random);
            return copy;
        }),
        ("Smart", Shuffle.Smart),
    ];

    public static void Run(string outDir)
    {
        var csv = new List<string> { "scenario,songs,artists,shuffle,mean_repeats,stddev,uniform_expected,fewest_possible,opens_with_artist0,uniform_opens_with_artist0" };
        Console.WriteLine($"same artist back to back, mean over {Runs:N0} shuffles (seeds 0..{Runs - 1}),");
        Console.WriteLine("and how often the queue starts with artist 0, the biggest (in the first scenario all are equal)\n");
        Console.WriteLine($"{"scenario",-30} {"shuffle",-14} {"mean",8} {"stddev",8} {"expected",9} {"fewest",7} {"opens0",8} {"uniform",8}");

        foreach (var (name, songs) in Scenarios)
        {
            var tracks = Tracks(songs);
            var n = tracks.Count;

            // a uniform shuffle: each of the n-1 neighbouring pairs is the same artist with chance sum c(c-1) / n(n-1)
            var expected = songs.Sum(c => (double)c * (c - 1)) / n;
            // the biggest artist needs a song of someone else between each of theirs
            var fewest = Math.Max(0, 2 * songs.Max() - n - 1);
            // a uniform shuffle starts with any song equally often
            var uniformOpens = (double)songs[0] / n;

            foreach (var (shuffleName, shuffle) in Shuffles)
            {
                var shuffles = Enumerable.Range(0, Runs).Select(seed => shuffle(tracks, new Random(seed))).ToList();
                var repeats = shuffles.Select(s => (double)BackToBack(s)).ToArray();
                var mean = repeats.Average();
                var stddev = Math.Sqrt(repeats.Sum(r => (r - mean) * (r - mean)) / (Runs - 1));
                // a shuffle that always starts the same way sounds broken, however few repeats it has
                var opens = shuffles.Count(s => s[0].Artist == "Artist 0") / (double)Runs;

                Console.WriteLine($"{name,-30} {shuffleName,-14} {mean,8:F2} {stddev,8:F2} {expected,9:F2} {fewest,7} {opens,8:P1} {uniformOpens,8:P1}");
                csv.Add(string.Join(',', $"\"{name}\"", n, songs.Length, shuffleName,
                    F(mean), F(stddev), F(expected), fewest, F(opens), F(uniformOpens)));
            }
        }

        Directory.CreateDirectory(outDir);
        var path = Path.Combine(outDir, "shuffle-repeats.csv");
        File.WriteAllLines(path, csv);
        Console.WriteLine($"\nwrote {path}");
    }

    static string F(double x) => x.ToString("F3", CultureInfo.InvariantCulture);

    static List<Track> Tracks(int[] songs) =>
        (from artist in Enumerable.Range(0, songs.Length)
         from n in Enumerable.Range(1, songs[artist])
         select new Track($"a{artist}-{n}", $"Song {n}", $"Artist {artist}", "Album", n, TimeSpan.FromMinutes(3))).ToList();

    public static int BackToBack(List<Track> tracks) =>
        tracks.Zip(tracks.Skip(1)).Count(pair => pair.First.Artist == pair.Second.Artist);
}
