using FlashManFight.Core.Duel;

namespace FlashManFight.Core.Smoke;

internal static class DuelChoreographerTests
{
    public static void runAll()
    {
        var songA = MusicCueSheet.referenceMiddleSegment();
        var duelA = DuelChoreographer.compose(songA);
        var errorsA = DuelVerifier.verify(duelA);
        if (errorsA.Count > 0)
        {
            Console.Error.WriteLine("Song A verification failed:\n  " + string.Join("\n  ", errorsA.Take(12)));
            Environment.Exit(1);
        }

        var songB = MusicCueSheet.upbeatRemixTrack();
        var duelB = DuelChoreographer.compose(songB);
        var errorsB = DuelVerifier.verify(duelB);
        if (errorsB.Count > 0)
        {
            Console.Error.WriteLine("Song B verification failed:\n  " + string.Join("\n  ", errorsB.Take(12)));
            Environment.Exit(1);
        }

        var seqA = duelA.Spans.Where(s => !s.IsHold).Select(s => s.BlockID).ToArray();
        var seqB = duelB.Spans.Where(s => !s.IsHold).Select(s => s.BlockID).ToArray();
        if (seqA.SequenceEqual(seqB))
        {
            Console.Error.WriteLine("Expected Song B to reorder exchange blocks differently from Song A.");
            Environment.Exit(1);
        }
        if (!duelB.Spans.Any(s => !s.BlueIsLead) || !duelB.Spans.Any(s => s.BlueIsLead))
        {
            Console.Error.WriteLine("Expected initiative role swaps between Blue and Red.");
            Environment.Exit(1);
        }

        Console.WriteLine($"PASS duel Song A [{string.Join(" -> ", seqA)}]");
        Console.WriteLine($"PASS duel Song B [{string.Join(" -> ", seqB)}]");
        Console.WriteLine("DUEL_CHOREO_CORE_OK");
    }
}
