using System;
using System.Threading;
using System.Threading.Tasks;
using System.Diagnostics;

class Program
{
    private const int SongDurationMs = 25000;
    private const int NoteDurationMs = 350;

    private static readonly (string Name, int[] Notes)[] Songs =
    {
        ("Calm Evening", new[] { 392, 440, 523, 0, 523, 440, 392, 0 }),
        ("Moonlight Garden", new[] { 330, 392, 494, 0, 494, 392, 330, 0 }),
        ("Gentle Rain", new[] { 440, 494, 587, 0, 587, 494, 440, 0 })
    };

    static void Main()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== SOFT MUSIC PLAYER ===");
            Console.WriteLine("1. Play Calm Evening");
            Console.WriteLine("2. Play Moonlight Garden");
            Console.WriteLine("3. Play Gentle Rain");
            Console.WriteLine("4. Exit");
            Console.Write("\nChoose an option: ");

            switch (Console.ReadLine())
            {
                case "1":
                    PlaySong(Songs[0]);
                    break;
                case "2":
                    PlaySong(Songs[1]);
                    break;
                case "3":
                    PlaySong(Songs[2]);
                    break;
                case "4":
                    return;
                default:
                    Console.WriteLine("Please choose 1-4.");
                    Thread.Sleep(1000);
                    break;
            }
        }
    }

    private static void PlaySong((string Name, int[] Notes) song)
    {
        Console.WriteLine($"\nPlaying: {song.Name}");
        Console.WriteLine("Press P to pause/resume, or S to stop.");
        var stopwatch = Stopwatch.StartNew();

        using (var pauseGate = new ManualResetEventSlim(true))
        using (var cancellation = new CancellationTokenSource())
        {
            Task playback = Task.Run(() =>
            {
                do
                {
                    foreach (int note in song.Notes)
                    {
                        pauseGate.Wait();
                        if (cancellation.IsCancellationRequested ||
                            stopwatch.ElapsedMilliseconds >= SongDurationMs)
                        {
                            return;
                        }

                        if (note == 0)
                            Thread.Sleep(NoteDurationMs);
                        else
                            Console.Beep(note, NoteDurationMs);

                        if (cancellation.IsCancellationRequested)
                            return;
                    }
                }
                while (stopwatch.ElapsedMilliseconds < SongDurationMs);
            });

            bool paused = false;
            while (!playback.IsCompleted)
            {
                if (Console.KeyAvailable)
                {
                    ConsoleKey key = Console.ReadKey(intercept: true).Key;
                    if (key == ConsoleKey.P)
                    {
                        paused = !paused;
                        if (paused)
                        {
                            stopwatch.Stop();
                            pauseGate.Reset();
                            Console.WriteLine("Paused. Press P to resume or S to stop.");
                        }
                        else
                        {
                            stopwatch.Start();
                            pauseGate.Set();
                            Console.WriteLine("Resumed.");
                        }
                    }
                    else if (key == ConsoleKey.S || key == ConsoleKey.Q)
                    {
                        cancellation.Cancel();
                        pauseGate.Set();
                    }
                }

                Thread.Sleep(20);
            }

            playback.GetAwaiter().GetResult();
        }
    }
}