# Terminal Music Player

- music player for the terminal, written in C# (.NET 10)
- plays music from a local folder, or streams it from a Subsonic server (Navidrome, Gonic, ...)
- keyboard only

## Features

- scan a folder and read tags (title, artist, album, track no., genre, year, duration)
- or load the library from a Subsonic server and stream the songs, nothing downloaded first
- browse artist -> album -> track
- play / pause / stop / next / previous / seek / volume
- queue: add, remove, reorder, clear
- now playing bar (track, progress, time)
- help screen with the keys
- album art (maybe)

## Keys

- `Enter` add the selected track, album or artist to the queue (starts playing if nothing is)
- `Space` pause / resume
- `n` / `p` next / previous track
- `x` stop
- `,` / `.` seek back / forward 5 seconds
- `+` / `-` volume
- `Delete` remove from the queue
- `Shift+Up` / `Shift+Down` move the selected track up / down the queue
- `c` clear the queue
- `s` shuffle / unshuffle the songs not played yet
- `a` autoplay on / off: when the queue runs out, play a recommended song
- `/` search (Up / Down pick, Enter add to the queue, Esc close)
- `Tab` switch between library and queue
- `?` help, `q` quit

## Algorithms

1. Smart shuffle - spreads each artist's songs out so the same artist doesn't play twice in a row
2. Recommendations - picks the next song when the queue runs out, from listening history and tags (`a` turns autoplay on / off)
3. Fuzzy search - search as you type, letters have to be in order but not next to each other

## Stack

- C# / .NET 10
- Terminal.Gui 2.5 (UI)
- LibVLCSharp 3.10 + libvlc (playback)
- TagLibSharp 2.3 (tags)
- xUnit (tests)
- BenchmarkDotNet 0.15 (benchmarks)

## Structure

- Core: library, queue, history, algorithms, player (no UI code)
- Tui: the terminal app
- Tests: xUnit tests for Core
- Bench: benchmarks and the shuffle simulation (only uses Core)
- the player is behind an IPlayer interface so tests can use a fake one
- the music comes from an IMusicSource: FolderSource (files) or SubsonicSource (a server)
- listening history is a log file per source under `~/.local/share/senior-project/` (AppData\Local on Windows)
- SubsonicClient talks to the server with HttpClient + System.Text.Json (no extra library)

## Requirements

- .NET 10 SDK
- VLC (on Windows / macOS it comes with a NuGet package)
- on Nix: `nix develop`

## Run

- `dotnet build`
- `dotnet test`
- `dotnet run --project Tui` (uses Music/ folder)
- `dotnet run --project Tui -- <folder>`
- `dotnet run --project Tui -- --server <url> --user <name> --password-file <file>`
  - the password is read from a file so it never shows up in the process list
  - the server has to be https (plain http only to this machine, for testing)

## Benchmarks

- `dotnet run -c Release --project Bench -- simulate`
  - same artist twice in a row, over 10,000 seeded shuffles, for 3 queues; writes `Bench/results/shuffle-repeats.csv`
  - also how often a shuffle starts with the biggest artist
- `dotnet run -c Release --project Bench -- --filter '*'`
  - search, shuffle and recommender timings with BenchmarkDotNet (several minutes); reports in `BenchmarkDotNet.Artifacts/`
  - the library is made up (seeded, a few artists with many songs and most with few) at 1,000 / 10,000 / 50,000 songs
- results and what they mean: `Bench/results/RESULTS.md`
- the greedy shuffle and Smith-Waterman scoring are at the bottom of `Shuffle.cs` and `FuzzySearch.cs`, commented out: they were checked and compared, and not used (see RESULTS.md)
