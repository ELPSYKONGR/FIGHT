using System.Text.Json;
using FlashManFight.Core.Samples;
using FlashManFight.Data;

internal static class MotionReviewChecks
{
    internal static void run()
    {
        var clips = MotionReviewClip.All;
        Check(clips.Count == 6 && clips.Select(c => c.ID).Distinct().Count() == 6, "stable, distinct action IDs");
        var takeFrames = (int)MathF.Round(NeonDuelTake.DURATION * NeonDuelTake.FPS);
        foreach (var clip in clips)
        {
            Check(clip.FirstFrame >= 0 && clip.LastFrame < takeFrames && clip.FrameCount > 1, "actual output frames only");
            var marks = clip.Landmarks.Select(k => k.Frame).ToArray();
            Check(marks.SequenceEqual(marks.Distinct().Order()) && marks[0] == clip.FirstFrame && marks[^1] == clip.LastFrame,
                "keys ordered within inclusive endpoints");
            Check(clip.sample(-1) == clip.sample(clip.FirstFrame) && clip.sample(999) == clip.sample(clip.LastFrame), "bounded seeking");
            Check(marks.All(f => clip.sample(f) == clip.Track.sample(f / (float)NeonDuelTake.FPS)), "same source poses");
        }
        Check(!typeof(MotionReviewFile).Assembly.GetReferencedAssemblies().Any(a => a.Name!.StartsWith("Godot")), "independent data layer");
        var dir = Directory.CreateTempSubdirectory("fight-review-test-");
        try
        {
            var cyan = new MotionReviewFile(dir.FullName, clips[0]);
            var red = new MotionReviewFile(dir.FullName, clips[3]);
            Check(!File.Exists(cyan.FilePath) && !File.Exists(red.FilePath), "opening makes no review");
            cyan.save(60, "落地\n再看支撑脚。", MotionVerdict.NeedsChanges);
            using (var stored = JsonDocument.Parse(File.ReadAllText(cyan.FilePath)))
            {
                Check(stored.RootElement.GetProperty("actionId").GetString() == clips[0].ID &&
                    stored.RootElement.GetProperty("actorId").GetString() == clips[0].Track.ID.Value, "stable on-disk identity keys");
            }
            cyan.save(43, "最高点", MotionVerdict.NeedsChanges);
            red.save(60, "沉身", MotionVerdict.Pending);
            var reloaded = new MotionReviewFile(dir.FullName, clips[0]);
            Check(reloaded.FrameNotes.Keys.SequenceEqual(new[] { 43, 60 }) && reloaded.FrameNotes[60] == "落地\n再看支撑脚。" &&
                reloaded.Verdict == MotionVerdict.NeedsChanges, "close/reopen preserves sorted Unicode multiline notes and verdict");
            Check(new MotionReviewFile(dir.FullName, clips[3]).FrameNotes[60] == "沉身", "same frame does not alias another action");
            var backup = Directory.GetFiles(Path.GetDirectoryName(cyan.FilePath)!, "cyan-jump-slam.json", SearchOption.AllDirectories);
            Check(backup.Length == 2, "one daily baseline and one current file");
            reloaded.save(43, "", MotionVerdict.Accepted);
            Rejects<IOException>(() => cyan.save(60, "stale", MotionVerdict.Pending));
            Rejects<ArgumentOutOfRangeException>(() => reloaded.save(70, "invalid", MotionVerdict.Pending));
            var next = new MotionReviewFile(dir.FullName, clips[0]);
            Check(next.FrameNotes.Count == 1 && next.FrameNotes.ContainsKey(60) && next.Verdict == MotionVerdict.Accepted,
                "clearing one frame preserves others; stale writes rejected");
            File.WriteAllText(cyan.FilePath, File.ReadAllText(red.FilePath));
            Rejects<InvalidDataException>(() => new MotionReviewFile(dir.FullName, clips[0]));
            File.WriteAllText(cyan.FilePath, "{invalid");
            Rejects<JsonException>(() => new MotionReviewFile(dir.FullName, clips[0]));
            Check(File.ReadAllText(cyan.FilePath) == "{invalid", "malformed notes not replaced");
        }
        finally
        {
            // Directory.CreateTempSubdirectory creates this private, unique child of the process temp root.
            if (dir.Parent?.FullName == Path.TrimEndingDirectorySeparator(Path.GetFullPath(Path.GetTempPath())) &&
                dir.Name.StartsWith("fight-review-test-", StringComparison.Ordinal))
            {
                dir.Delete(true);
            }
        }
        Console.WriteLine("MOTION_REVIEW_DATA_OK");

        static void Check(bool condition, string contract)
        {
            if (!condition)
            {
                throw new InvalidOperationException(contract);
            }
        }

        static void Rejects<T>(Action action) where T : Exception
        {
            try
            {
                action();
            }
            catch (T)
            {
                return;
            }
            throw new InvalidOperationException($"Expected {typeof(T).Name}");
        }
    }
}
