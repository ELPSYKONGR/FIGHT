using FlashManFight.Core.ECS;

// Infrastructure contracts only: failures throw and cause a non-zero process exit.
var world = new ECSWorld();
var a = new EntityID("marker-A");
var b = new EntityID("marker-B");
var c = new EntityID("marker-C");
var point = new StagePositionComponent(5, 9);
var moved = new StagePositionComponent(-7, 11);

Check(!typeof(ECSWorld).Assembly.GetReferencedAssemblies().Any(name =>
    name.Name!.StartsWith("Godot", StringComparison.OrdinalIgnoreCase)), "core assembly has no Godot reference");
Rejects<ArgumentException>(() => new EntityID(" "), "blank ID");
Rejects<ArgumentException>(() => world.addEntity(default), "uninitialized ID");
Rejects<KeyNotFoundException>(() => world.setPosition(a, point), "unknown entity");
world.addEntity(c);
world.addEntity(b);
world.addEntity(a);
Rejects<ArgumentException>(() => world.addEntity(new EntityID(a.Value)), "duplicate ID by value");
Check(StageSnapshotSystem.capture(world).Count == 0, "unpositioned entities excluded");
world.setPosition(c, moved);
Check(StageSnapshotSystem.capture(world).Single().ID == c, "one positioned entity");
world.setPosition(a, point);
world.setPosition(b, point);
var before = StageSnapshotSystem.capture(world);
Check(before.Select(row => row.ID).SequenceEqual(new[] { a, b, c }), "three entities in ordinal order");

var replay = new ECSWorld();
foreach (var row in before)
{
    replay.addEntity(row.ID);
    replay.setPosition(row.ID, row.Position);
}
Check(before.SequenceEqual(StageSnapshotSystem.capture(replay)), "different insertion order, same snapshot");
world.setPosition(a, moved);
Check(before[0].Position == point && StageSnapshotSystem.capture(world)[0].Position == moved, "captured data stays frozen");
Rejects<NotSupportedException>(() => ((IList<(EntityID, StagePositionComponent)>)before).Clear(), "view cannot mutate captured rows");
FlashManFight.Core.Smoke.DuelChoreographerTests.runAll();
FlashManFight.Core.Smoke.Motion3DTests.runAll();
FlashManFight.Core.Smoke.SoloMotionTests.runAll();
FlashManFight.Core.Smoke.ActionFlowTests.runAll();
FlashManFight.Core.Smoke.SparkyStudyTests.runAll();
FlashManFight.Core.Smoke.ReversalMotionTests.runAll();
Console.WriteLine("CORE_SMOKE_OK");

// Fail immediately and name the contract that regressed.
static void Check(bool isValid, string name)
{
    if (!isValid)
    {
        throw new InvalidOperationException(name);
    }
    Console.WriteLine($"PASS {name}");
}

// A wrong exception type is not a pass; it propagates to the runner.
static void Rejects<T>(Action action, string name) where T : Exception
{
    try
    {
        action();
    }
    catch (T)
    {
        Console.WriteLine($"PASS {name}");
        return;
    }
    throw new InvalidOperationException($"Expected {typeof(T).Name}: {name}");
}
