using Core;

namespace Bench;

public enum QueryKind
{
    // the first key press: one letter matches almost everything, so the most results to sort
    OneLetter,
    // first letters of a title's words, like "dsotm"
    Initials,
    // four letters from the middle of a word
    Fragment,
    // a word of the artist and the start of a word of the title, like "floyd mon"
    TwoWords,
    // letters no song has in that order, so every song is read to the end and fails
    NoMatch,
}

// a query of each kind, built from a song in the library so it has something to find
public static class Queries
{
    public static string For(QueryKind kind, IReadOnlyList<Track> tracks, int seed)
    {
        var random = new Random(seed);
        Track Pick(Func<Track, bool> fits)
        {
            // the generated library always has some, but don't loop forever if it didn't
            for (var tries = 0; tries < 10_000; tries++)
            {
                var track = tracks[random.Next(tracks.Count)];
                if (fits(track))
                    return track;
            }
            return tracks[0];
        }

        string[] Words(string s) => s.ToLowerInvariant().Split(' ', StringSplitOptions.RemoveEmptyEntries);

        switch (kind)
        {
            case QueryKind.OneLetter:
                return "e";
            case QueryKind.Initials:
                var title = Words(Pick(t => Words(t.Title).Length >= 3).Title);
                return new string(title.Select(w => w[0]).ToArray());
            case QueryKind.Fragment:
                var word = Words(Pick(t => Words(t.Title).Any(w => w.Length >= 7)).Title).First(w => w.Length >= 7);
                return word.Substring(2, 4);
            case QueryKind.TwoWords:
                var track = Pick(_ => true);
                var titleWord = Words(track.Title)[0];
                return $"{Words(track.Artist)[^1]} {titleWord[..Math.Min(3, titleWord.Length)]}";
            case QueryKind.NoMatch:
                return "qzxj";
            default:
                throw new ArgumentOutOfRangeException(nameof(kind));
        }
    }
}
