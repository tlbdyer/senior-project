namespace Core;

// a track with the text a search looks at, lower-cased once
public record Searchable(Track Track, string Text);

// algorithm 3
public static class FuzzySearch
{
    const int WordStartBonus = 3;
    const int ConsecutiveBonus = 1;

    // once per library: lower-casing on every key press allocated a new string per track (Bench/results)
    public static List<Searchable> Prepare(IEnumerable<Track> tracks) =>
        tracks.Select(t => new Searchable(t, $"{t.Title} {t.Artist} {t.Album}".ToLowerInvariant())).ToList();

    public static List<Track> Search(string query, IEnumerable<Track> tracks) => Search(query, Prepare(tracks));

    // tracks matching every query word, best first
    // O(n * text length)
    public static List<Track> Search(string query, IReadOnlyList<Searchable> library)
    {
        var words = query.ToLowerInvariant().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (words.Length == 0)
            return library.Select(s => s.Track).ToList();

        var results = new List<(int Score, Track Track)>();
        foreach (var (track, text) in library)
        {
            var total = 0;
            var matched = true;
            foreach (var word in words)
            {
                if (Score(word, text) is not int score)
                {
                    matched = false;
                    break;
                }
                total += score;
            }

            if (matched)
                results.Add((total, track));
        }

        // stable sort: equal scores keep library order
        return results.OrderByDescending(r => r.Score).Select(r => r.Track).ToList();
    }

    // null if word's letters aren't all in text, in order
    // word starts and adjacent letters add, skipped letters subtract
    public static int? Score(string word, string text)
    {
        // step 1: forward, find where the first full match ends
        var i = 0;
        foreach (var c in word)
        {
            while (i < text.Length && text[i] != c)
                i++;
            if (i == text.Length)
                return null;
            i++;
        }
        var end = i - 1;

        // step 2: back from end, shortest window, scoring as we go
        var score = 0;
        var j = end;
        var after = -1;   // where the next letter matched, -1 for the last one
        for (var k = word.Length - 1; k >= 0; k--)
        {
            // step 1 found every letter, so j can't run off the start
            while (text[j] != word[k])
                j--;
            if (j == 0 || !char.IsLetterOrDigit(text[j - 1]))
                score += WordStartBonus;
            // otherwise spread-out word starts beat a match in one piece
            if (j + 1 == after)
                score += ConsecutiveBonus;
            after = j;
            j--;
        }
        var start = j + 1;

        var gaps = end - start + 1 - word.Length;
        return score - gaps;
    }

    // not used, kept for the comparison in the thesis (3.4.2): Smith-Waterman, the best-scoring match rather than
    // the first one Score finds. Same bonuses and penalties, never a lower score, but O(text length * word length)
    // per song instead of O(text length); "mo" in "harmony of the moon" scores 4 here and 1 in Score
    // public static int? ScoreOptimal(string word, string text)
    // {
    //     const int None = int.MinValue / 2;
    //     var last = new int[text.Length];   // row i-1: best score with word[i-1] matched at j
    //     var row = new int[text.Length];
    //     for (var i = 0; i < word.Length; i++)
    //     {
    //         // best of last[k] + k over k < j-1; a gap of j-k-1 letters then costs (last[k] + k) - (j-1)
    //         var gapBest = None;
    //         for (var j = 0; j < text.Length; j++)
    //         {
    //             if (i > 0 && j >= 2 && last[j - 2] > None)
    //                 gapBest = Math.Max(gapBest, last[j - 2] + j - 2);
    //
    //             row[j] = None;
    //             if (text[j] != word[i])
    //                 continue;
    //
    //             var here = j == 0 || !char.IsLetterOrDigit(text[j - 1]) ? WordStartBonus : 0;
    //             if (i == 0)
    //             {
    //                 row[j] = here;
    //                 continue;
    //             }
    //             var next = j >= 1 && last[j - 1] > None ? last[j - 1] + ConsecutiveBonus : None;
    //             var gap = gapBest > None ? gapBest - (j - 1) : None;
    //             if (Math.Max(next, gap) > None)
    //                 row[j] = here + Math.Max(next, gap);
    //         }
    //         (last, row) = (row, last);
    //     }
    //
    //     var best = word.Length == 0 ? 0 : last.DefaultIfEmpty(None).Max();
    //     return best > None ? best : null;
    // }
}
