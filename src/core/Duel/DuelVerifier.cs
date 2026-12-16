namespace FlashManFight.Core.Duel;

/// <summary>
/// Quarter-frame physical and causal verifier for compiled two-actor duels:
/// Validates limb slack, foot locking, ground bounds, self-blade clearance, true blade intersection on clashes,
/// and true head/body clearance on ducked whiffs.
/// </summary>
public static class DuelVerifier
{
    public static IReadOnlyList<string> verify(CompiledDuel duel)
    {
        var errors = new List<string>();
        var prev = duel.sample(0f);
        for (var t = 0f; t <= duel.TotalFrames; t += .25f)
        {
            var cur = duel.sample(t);
            var blockID = duel.spanAt(t).BlockID;
            checkActor($"Blue {blockID}", cur.Blue, prev.Blue, t, errors);
            checkActor($"Red {blockID}", cur.Red, prev.Red, t, errors);
            prev = cur;
        }

        // Verify causal combat outcomes at every event anchor!
        foreach (var ev in duel.Events)
        {
            var (bPose, rPose) = duel.sample(ev.Frame);
            var bRig = StickRig.solve(bPose);
            var rRig = StickRig.solve(rPose);
            var (bladeDist, _) = Vec2.segmentToSegmentClosest(bRig.Emitter, bRig.Tip, rRig.Emitter, rRig.Tip);

            if (ev.Kind is ExchangeImpact.ClashMedium or ExchangeImpact.ClashHeavy or ExchangeImpact.BladeLockStart)
            {
                if (bladeDist > 12f)
                {
                    errors.Add($"{ev.BlockID} @ F{ev.Frame:F1}: blades missed clash (dist={bladeDist:F1}px)");
                }
            }
            else if (ev.Kind == ExchangeImpact.WhiffWhoosh)
            {
                var attackerRig = ev.BlueIsLead ? bRig : rRig;
                var defenderRig = ev.BlueIsLead ? rRig : bRig;
                var headClearance = Vec2.pointToSegmentDistance(defenderRig.Head, attackerRig.Emitter, attackerRig.Tip);
                if (headClearance < StickRig.DIAMETER * .5f + 4f)
                {
                    errors.Add($"{ev.BlockID} @ F{ev.Frame:F1}: whiff hit ducking head (clearance={headClearance:F1}px)");
                }
            }
        }

        return errors;
    }

    private static void checkActor(string name, StickPose p, StickPose prev, float t, List<string> errors)
    {
        var r = StickRig.solve(p);
        foreach (var sole in new[] { r.FrontSole, r.RearSole })
        {
            var slack = StickRig.THIGH + StickRig.SHIN - r.Hip.distanceTo(sole + StickRig.s_ankleOffset);
            AddIf(slack < 1f, $"{name} leg overstretched ({slack:F1}px) @ F{t:F2}", errors);
        }
        CheckArm(r.RightShoulder, r.RightElbow, r.Grip, "right");
        CheckArm(r.LeftShoulder, r.LeftElbow, r.LeftHand, "left");
        var prevRig = StickRig.solve(prev);
        var elbowStep = MathF.Max(r.RightElbow.distanceTo(prevRig.RightElbow), r.LeftElbow.distanceTo(prevRig.LeftElbow));
        AddIf(elbowStep > .60f * StickRig.DIAMETER * .25f,
            $"{name} elbow jumps ({elbowStep:F1}px/quarter-frame) @ F{t:F2}", errors);

        AddIf(p.FrontLift < -.01f || p.RearLift < -.01f, $"{name} sole below ground @ F{t:F2}", errors);
        if (!p.Airborne)
        {
            AddIf(MathF.Min(p.FrontLift, p.RearLift) > .05f, $"{name} no supporting foot @ F{t:F2}", errors);
        }
        AddIf(Slides(prev.FrontX, prev.FrontLift, p.FrontX, p.FrontLift) ||
              Slides(prev.RearX, prev.RearLift, p.RearX, p.RearLift),
            $"{name} planted foot slides @ F{t:F2}", errors);

        AddIf(MathF.Max(r.Tip.Y, r.Emitter.Y) > -2f, $"{name} blade hits ground @ F{t:F2}", errors);
        if (!p.Back)
        {
            var headDist = Vec2.pointToSegmentDistance(r.Head, r.Emitter, r.Tip);
            AddIf(headDist <= StickRig.DIAMETER * .5f + 1.5f, $"{name} blade crosses own head @ F{t:F2}", errors);
            for (var i = 0; i <= 10; i++)
            {
                var u = i / 10f;
                var spine = r.Hip * ((1f - u) * (1f - u)) + r.SpineMid * (2f * (1f - u) * u) + r.Shoulder * (u * u);
                AddIf(Vec2.pointToSegmentDistance(spine, r.Emitter, r.Tip) <= 9.4f,
                    $"{name} blade crosses own torso @ F{t:F2}", errors);
            }
        }

        void CheckArm(Vec2 shoulder, Vec2 elbow, Vec2 hand, string side)
        {
            var span = hand - shoulder;
            var slack = StickRig.UPPER_ARM + StickRig.FOREARM - span.Length;
            AddIf(slack < .5f, $"{name} {side} arm overstretched ({slack:F1}px) @ F{t:F2}", errors);
            var upper = elbow.distanceTo(shoulder);
            var lower = hand.distanceTo(elbow);
            // 屏幕投影允许景深缩短；两个骨段须能用同一肘部深度还原为固定长度。
            var depthSquared = StickRig.UPPER_ARM * StickRig.UPPER_ARM - upper * upper;
            AddIf(depthSquared < -.1f || MathF.Abs(lower * lower + depthSquared - StickRig.FOREARM * StickRig.FOREARM) > .2f,
                $"{name} {side} arm bone length changed @ F{t:F2}", errors);
            var along = Vec2.dot(elbow - shoulder, span.normalized());
            var baseline = shoulder + span.normalized() * along;
            AddIf(elbow.Y < baseline.Y - .01f,
                $"{name} {side} elbow bends upward @ F{t:F2}", errors);
            AddIf(span.X * p.Facing < 0f && span.Y > 0f && elbow.Y < shoulder.Y - .01f,
                $"{name} {side} rear arm dislocated @ F{t:F2}", errors);
        }

        static void AddIf(bool bad, string label, List<string> list)
        {
            var prefix = label.Split('@')[0];
            if (bad && !list.Any(e => e.StartsWith(prefix, StringComparison.Ordinal)))
            {
                list.Add(label);
            }
        }

        static bool Slides(float x0, float lift0, float x1, float lift1) =>
            lift0 < .01f && lift1 < .01f && MathF.Abs(x1 - x0) > .05f;
    }
}
