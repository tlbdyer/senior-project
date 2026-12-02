using Core;

namespace Bench;

// a made-up library shaped like a real one, the same every time for the same seed
// a few artists have a lot of songs and most have few: songs per artist follow Zipf's law (s = 1)
public static class LibraryGen
{
    const int SongsPerArtist = 20;

    static readonly string[] Words =
    [
        "love", "night", "heart", "dream", "fire", "rain", "light", "dark", "moon", "sun",
        "river", "road", "home", "time", "song", "blue", "gold", "silver", "black", "white",
        "summer", "winter", "city", "ocean", "star", "sky", "wild", "lost", "young", "old",
        "dance", "money", "electric", "golden", "broken", "silent", "burning", "falling", "running", "waiting",
        "midnight", "morning", "evening", "paradise", "highway", "garden", "mountain", "desert", "island", "valley",
        "angel", "devil", "ghost", "stranger", "lover", "child", "king", "queen", "soldier", "sailor",
        "window", "mirror", "shadow", "thunder", "lightning", "storm", "wind", "snow", "flower", "rose",
        "glass", "stone", "iron", "velvet", "crystal", "diamond", "neon", "radio", "television", "machine",
        "harvest", "kingdom", "empire", "echo", "signal", "wave", "tide", "harbor", "station", "airport",
        "yesterday", "tomorrow", "forever", "never", "always", "again", "alone", "together", "away", "under",
        "orange", "purple", "crimson", "violet", "emerald", "scarlet", "amber", "grey", "green", "red",
        "boy", "girl", "man", "woman", "people", "friend", "brother", "sister", "mother", "father",
        "side", "edge", "line", "circle", "square", "corner", "street", "avenue", "bridge", "tower",
        "fever", "sugar", "honey", "whiskey", "wine", "coffee", "cigarette", "candle", "paper", "letter",
        "secret", "promise", "memory", "story", "question", "answer", "reason", "season", "chance", "trouble",
        "holy", "sweet", "bitter", "cold", "warm", "slow", "fast", "loud", "quiet", "strange",
        "north", "south", "east", "west", "atlantic", "pacific", "london", "paris", "berlin", "tokyo",
        "animal", "tiger", "wolf", "horse", "bird", "raven", "dove", "snake", "lion", "fox",
    ];

    static readonly string[] Genres =
    [
        "Rock", "Pop", "Jazz", "Electronic", "Hip-Hop", "Folk", "Classical", "Metal",
        "Blues", "Soul", "Country", "Ambient", "Punk", "Reggae", "Indie",
    ];

    public static List<Track> Make(int count, int seed)
    {
        var random = new Random(seed);
        var artists = Math.Max(1, count / SongsPerArtist);
        var names = new HashSet<string>();
        var tracks = new List<Track>(count);

        foreach (var songs in ZipfCounts(artists, count))
        {
            // grouping is by name, so two artists can't share one
            string artist;
            do
                artist = Phrase(random, 1, 3);
            while (!names.Add(artist));

            var genre = Genres[random.Next(Genres.Length)];
            var year = random.Next(1960, 2026);

            var left = songs;
            while (left > 0)
            {
                var albumSize = Math.Min(left, random.Next(8, 15));
                var album = Phrase(random, 1, 4);
                for (var n = 1; n <= albumSize; n++)
                {
                    tracks.Add(new Track(
                        $"t{tracks.Count}",
                        Phrase(random, 1, 5),
                        artist,
                        album,
                        n,
                        TimeSpan.FromSeconds(random.Next(120, 420)),
                        genre,
                        year));
                }
                left -= albumSize;
                year = Math.Min(2025, year + random.Next(1, 4));
            }
        }
        return tracks;
    }

    // songs per artist in proportion to 1/rank, adding up to total exactly
    public static int[] ZipfCounts(int artists, int total)
    {
        var weights = Enumerable.Range(1, artists).Select(rank => 1.0 / rank).ToArray();
        var sum = weights.Sum();
        var exact = weights.Select(w => total * w / sum).ToArray();
        var counts = exact.Select(x => (int)x).ToArray();

        // what flooring left over goes to the largest fractions
        var left = total - counts.Sum();
        foreach (var i in Enumerable.Range(0, artists).OrderByDescending(i => exact[i] - counts[i]).Take(left))
            counts[i]++;
        return counts;
    }

    static string Phrase(Random random, int min, int max)
    {
        var words = Enumerable.Range(0, random.Next(min, max + 1))
            .Select(_ => Words[random.Next(Words.Length)])
            .Select(w => char.ToUpperInvariant(w[0]) + w[1..]);
        return string.Join(' ', words);
    }
}
