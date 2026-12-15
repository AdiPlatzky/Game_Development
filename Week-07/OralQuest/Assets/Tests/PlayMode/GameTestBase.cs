using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using NUnit.Framework;
using UnityEngine;

/// <summary>
/// Base class of the PlayMode bot tests. It follows the course pattern: a fixed simulated frame
/// length (Time.captureDeltaTime, not Time.timeScale), a seeded Random, async tests that wait with
/// Awaitable.NextFrameAsync, and a SetUp/TearDown that restores the clock and the logs.
/// The game never references this class; the tests only listen to the game's events.
/// </summary>
public abstract class GameTestBase
{
    protected const float FrameSeconds = SignalSimulation.FrameSeconds;
    /// <summary>Number of seeded games per balance configuration.</summary>
    protected const int GamesPerConfiguration = 20;
    protected const int FirstSeed = 1;
    private const int StartupFrames = 3;

    private float savedCaptureDeltaTime;
    private LogType savedLogFilter;
    private GameSession activeSession;

    [SetUp]
    public void SetUpClockAndLogs()
    {
        savedCaptureDeltaTime = Time.captureDeltaTime;
        Time.captureDeltaTime = FrameSeconds;

        // Hide the game's per-frame Debug.Log noise; warnings and errors stay visible.
        // An unexpected error log still fails the test (Unity Test Framework default).
        savedLogFilter = Debug.unityLogger.filterLogType;
        Debug.unityLogger.filterLogType = LogType.Warning;
    }

    [TearDown]
    public void TearDownClockAndLogs()
    {
        activeSession?.Dispose();
        activeSession = null;
        Time.captureDeltaTime = savedCaptureDeltaTime;
        Debug.unityLogger.filterLogType = savedLogFilter;
    }

    /// <summary>Plays one game with the bot and returns its numbers.</summary>
    protected async Task<GameRunResult> PlayAsync(GameRunOptions options, IPlayerBot bot)
    {
        UnityEngine.Random.InitState(options.Seed);
        using (var session = new GameSession(options))
        {
            activeSession = session;
            // Start() of the loader and the spawner runs in the first frame after the objects were activated.
            for (int frame = 0; frame < StartupFrames && !session.Started; frame++)
                await Awaitable.NextFrameAsync();
            Assert.IsTrue(session.Started, "The level did not start.");

            while (!session.Solved && session.SimulatedSeconds < options.MaxSimulatedSeconds)
            {
                if (options.StopAfterSimulatedSeconds > 0f && session.SimulatedSeconds >= options.StopAfterSimulatedSeconds)
                    break;
                bot.Tick(session, Time.deltaTime);
                await Awaitable.NextFrameAsync();
                session.Advance(Time.deltaTime);
            }

            GameRunResult result = session.BuildResult(bot);
            activeSession = null;
            return result;
        }
    }

    /// <summary>Plays one game per seed. The same seeds make two configurations comparable.</summary>
    protected async Task<List<GameRunResult>> PlayManyAsync(int games,
        Func<int, GameRunOptions> makeOptions, Func<int, IPlayerBot> makeBot)
    {
        var results = new List<GameRunResult>(games);
        for (int i = 0; i < games; i++)
        {
            int seed = FirstSeed + i;
            results.Add(await PlayAsync(makeOptions(seed), makeBot(seed)));
        }
        return results;
    }

    protected static float Mean(IEnumerable<GameRunResult> results, Func<GameRunResult, float> pick)
    {
        float sum = 0f;
        int count = 0;
        foreach (GameRunResult result in results)
        {
            sum += pick(result);
            count++;
        }
        return count == 0 ? 0f : sum / count;
    }

    protected static float Rate(IEnumerable<GameRunResult> results, Func<GameRunResult, bool> test)
    {
        return Mean(results, r => test(r) ? 1f : 0f);
    }

    protected static string WriteReport(string fileName, IEnumerable<GameRunResult> results)
    {
        var rows = new List<string>();
        foreach (GameRunResult result in results) rows.Add(result.ToCsvRow());
        string path = CsvReport.Write(fileName, GameRunResult.CsvHeader, rows);
        TestContext.WriteLine("Report written: " + path);
        return path;
    }
}
