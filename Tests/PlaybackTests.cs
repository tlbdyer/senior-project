using Core;

namespace Tests;

public class PlaybackTests
{
    readonly FakePlayer player = new();

    static Track T(string title) =>
        new($"{title}.mp3", title, "Artist", "Album", 1, TimeSpan.FromSeconds(180));

    Playback PlaybackOf(params string[] titles)
    {
        var queue = new Queue();
        foreach (var title in titles)
            queue.Add(T(title));
        return new Playback(queue, player, new FakeSource());
    }

    [Fact]
    public void NothingPlaysAtTheStart()
    {
        var playback = PlaybackOf("A", "B");

        Assert.Null(playback.NowPlaying);
        Assert.Null(player.Playing);
        Assert.Equal(TimeSpan.Zero, playback.Position);
    }

    [Fact]
    public void NextPlaysTheQueueInOrder()
    {
        var playback = PlaybackOf("A", "B");

        playback.PlayNext();
        Assert.Equal("A", playback.NowPlaying?.Title);
        Assert.Equal("stream/A.mp3", player.Playing);

        playback.PlayNext();
        Assert.Equal("B", playback.NowPlaying?.Title);
        Assert.Equal("stream/B.mp3", player.Playing);
    }

    [Fact]
    public void NextAtTheEndStops()
    {
        var playback = PlaybackOf("A");

        playback.PlayNext();
        playback.PlayNext();

        Assert.Null(playback.NowPlaying);
        Assert.Null(player.Playing);
    }

    [Fact]
    public void NextOnAnEmptyQueueStaysStopped()
    {
        var playback = PlaybackOf();

        playback.PlayNext();

        Assert.Null(playback.NowPlaying);
    }

    [Fact]
    public void TracksAddedAfterTheEndPlayNext()
    {
        var playback = PlaybackOf("A");
        playback.PlayNext();
        playback.PlayNext();

        playback.Queue.Add(T("B"));
        playback.PlayNext();

        Assert.Equal("B", playback.NowPlaying?.Title);
    }

    [Fact]
    public void PreviousGoesBack()
    {
        var playback = PlaybackOf("A", "B");
        playback.PlayNext();
        playback.PlayNext();

        playback.PlayPrevious();

        Assert.Equal("A", playback.NowPlaying?.Title);
        Assert.Equal("stream/A.mp3", player.Playing);
    }

    [Fact]
    public void PreviousAtTheFirstTrackKeepsPlayingIt()
    {
        var playback = PlaybackOf("A", "B");
        playback.PlayNext();

        playback.PlayPrevious();

        Assert.Equal("A", playback.NowPlaying?.Title);
    }

    [Fact]
    public void EndOfATrackPlaysTheNextOne()
    {
        var playback = PlaybackOf("A", "B");
        playback.PlayNext();

        player.EndTrack();

        Assert.Equal("B", playback.NowPlaying?.Title);
        Assert.Equal("stream/B.mp3", player.Playing);
    }

    [Fact]
    public void EndOfTheLastTrackStops()
    {
        var playback = PlaybackOf("A");
        playback.PlayNext();

        player.EndTrack();

        Assert.Null(playback.NowPlaying);
        Assert.Null(player.Playing);
    }

    [Fact]
    public void PlayingIndexFollowsThePlayingTrack()
    {
        var playback = PlaybackOf("A", "B", "C");
        Assert.Equal(-1, playback.PlayingIndex);

        playback.PlayNext();
        Assert.Equal(0, playback.PlayingIndex);
        playback.PlayNext();
        Assert.Equal(1, playback.PlayingIndex);

        playback.Stop();
        Assert.Equal(-1, playback.PlayingIndex);
    }

    [Fact]
    public void RemovingThePlayingTrackLeavesNoRowMarked()
    {
        var playback = PlaybackOf("A", "B", "C");
        playback.PlayNext();
        playback.PlayNext();

        playback.Queue.Remove(1);

        // B still plays, but it isn't in the queue any more, so no row is it
        Assert.Equal("B", playback.NowPlaying?.Title);
        Assert.Equal(-1, playback.PlayingIndex);

        player.EndTrack();
        Assert.Equal("C", playback.NowPlaying?.Title);
        Assert.Equal(1, playback.PlayingIndex);
    }

    [Fact]
    public void RemovingTheFirstTrackWhilePlayingIt()
    {
        var playback = PlaybackOf("A", "B");
        playback.PlayNext();

        playback.Queue.Remove(0);

        Assert.Equal(-1, playback.PlayingIndex);
    }

    [Fact]
    public void RemovingAnEarlierTrackMovesTheMarkerWithIt()
    {
        var playback = PlaybackOf("A", "B", "C");
        playback.PlayNext();
        playback.PlayNext();
        playback.PlayNext();

        playback.Queue.Remove(0);

        Assert.Equal("C", playback.Queue.Tracks[playback.PlayingIndex].Title);
        Assert.Equal(1, playback.PlayingIndex);
    }

    [Fact]
    public void RemovingThePlayingTrackStillPlaysTheOneAfterIt()
    {
        var playback = PlaybackOf("A", "B", "C");
        playback.PlayNext();
        playback.PlayNext();

        playback.Queue.Remove(1);
        player.EndTrack();

        Assert.Equal("C", playback.NowPlaying?.Title);
    }

    [Fact]
    public void TogglePausePausesThenResumes()
    {
        var playback = PlaybackOf("A");
        playback.PlayNext();

        playback.TogglePause();
        Assert.True(playback.Paused);
        Assert.True(player.Paused);

        playback.TogglePause();
        Assert.False(playback.Paused);
        Assert.False(player.Paused);
    }

    [Fact]
    public void TogglePauseDoesNothingWhenStopped()
    {
        var playback = PlaybackOf("A");

        playback.TogglePause();

        Assert.False(playback.Paused);
        Assert.False(player.Paused);
    }

    [Fact]
    public void PlayingANewTrackUnpauses()
    {
        var playback = PlaybackOf("A", "B");
        playback.PlayNext();
        playback.TogglePause();

        playback.PlayNext();

        Assert.False(playback.Paused);
    }

    [Fact]
    public void SeekMovesFromThePosition()
    {
        var playback = PlaybackOf("A");
        playback.PlayNext();

        playback.Seek(TimeSpan.FromSeconds(5));
        playback.Seek(TimeSpan.FromSeconds(5));

        Assert.Equal(TimeSpan.FromSeconds(10), player.Position);
    }

    [Fact]
    public void SeekStopsAtTheStart()
    {
        var playback = PlaybackOf("A");
        playback.PlayNext();

        playback.Seek(TimeSpan.FromSeconds(-5));

        Assert.Equal(TimeSpan.Zero, player.Position);
    }

    [Fact]
    public void SeekStopsAtTheEnd()
    {
        var playback = PlaybackOf("A");
        playback.PlayNext();
        player.Duration = TimeSpan.FromSeconds(60);

        playback.Seek(TimeSpan.FromSeconds(100));

        Assert.Equal(TimeSpan.FromSeconds(60), player.Position);
    }

    [Fact]
    public void DurationComesFromTheTagsUntilThePlayerKnowsIt()
    {
        var playback = PlaybackOf("A");
        playback.PlayNext();
        Assert.Equal(TimeSpan.FromSeconds(180), playback.Duration);

        player.Duration = TimeSpan.FromSeconds(181);
        Assert.Equal(TimeSpan.FromSeconds(181), playback.Duration);
    }

    [Fact]
    public void VolumeStaysBetween0And100()
    {
        var playback = PlaybackOf("A");
        Assert.Equal(100, player.Volume);

        playback.ChangeVolume(10);
        Assert.Equal(100, playback.Volume);

        playback.ChangeVolume(-30);
        Assert.Equal(70, player.Volume);

        playback.ChangeVolume(-100);
        Assert.Equal(0, player.Volume);
    }

    [Fact]
    public void TrackChangedFiresOnPlayAndStop()
    {
        var playback = PlaybackOf("A");
        var changes = 0;
        playback.TrackChanged += () => changes++;

        playback.PlayNext();
        playback.PlayNext();

        Assert.Equal(2, changes);
    }

    // remembers what it was told, always recommends "Rec"
    class FakeRecommender : IRecommender
    {
        public List<(string Title, bool Finished)> Recorded { get; } = [];

        public void Record(Track track, bool finished) => Recorded.Add((track.Title, finished));

        public Track? Recommend(Track last, Library library, Random random) => T("Rec");
    }

    readonly FakeRecommender recommender = new();

    Playback AutoplayOf(params string[] titles)
    {
        var queue = new Queue();
        foreach (var title in titles)
            queue.Add(T(title));
        return new Playback(queue, player, new FakeSource(), new Library([]), recommender, new Random(1));
    }

    [Fact]
    public void ATrackThatEndsIsRecordedAsFinished()
    {
        var playback = AutoplayOf("A", "B");
        playback.PlayNext();

        player.EndTrack();

        Assert.Equal([("A", true)], recommender.Recorded);
    }

    [Fact]
    public void NextRecordsTheTrackAsSkipped()
    {
        var playback = AutoplayOf("A", "B");
        playback.PlayNext();

        playback.PlayNext();

        Assert.Equal([("A", false)], recommender.Recorded);
    }

    [Fact]
    public void AutoplayQueuesARecommendationWhenTheQueueRunsOut()
    {
        var playback = AutoplayOf("A");
        playback.PlayNext();

        player.EndTrack();

        Assert.Equal("Rec", playback.NowPlaying?.Title);
        Assert.Equal(["A", "Rec"], playback.Queue.Tracks.Select(t => t.Title));
        Assert.Equal("stream/Rec.mp3", player.Playing);
    }

    [Fact]
    public void WithAutoplayOffTheEndOfTheQueueStops()
    {
        var playback = AutoplayOf("A");
        playback.ToggleAutoplay();
        playback.PlayNext();

        player.EndTrack();

        Assert.False(playback.Autoplay);
        Assert.Null(playback.NowPlaying);
        Assert.Single(playback.Queue.Tracks);
    }

    [Fact]
    public void AFailedTrackIsSkippedButNotRecordedOrFollowedByAutoplay()
    {
        var playback = AutoplayOf("A", "B");
        playback.PlayNext();

        player.FailTrack();
        Assert.Equal("B", playback.NowPlaying?.Title);

        player.FailTrack();
        Assert.Null(playback.NowPlaying);
        Assert.Empty(recommender.Recorded);
    }
}
