#if CLIENT_CORE_TESTS
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using GustavosGame.Client;

internal static class Program
{
    static int passed;
    static void Check(bool value, string name) { if (!value) throw new Exception(name); passed++; Console.WriteLine("PASS " + name); }
    static async Task Main()
    {
        int writes = 0;
        Check(DeviceIdentity.GetOrCreate("existing-account", () => "new", _ => writes++) == "existing-account" && writes == 0, "existing device identity is never overwritten");
        string saved = null;
        Check(DeviceIdentity.GetOrCreate("", () => "first", value => saved = value) == "first" && saved == "first", "first device identity is persisted before connection");
        var revisions = new StateRevisionGate();
        Check(revisions.TryAccept(10) && !revisions.TryAccept(9) && revisions.TryAccept(10) && revisions.TryAccept(11), "old snapshots are rejected; equal revision can refresh metadata");
        Check(!revisions.TryAccept(null), "unversioned snapshots cannot replace versioned state");
        Check(ClientTimers.IsDue(100, 100) && !ClientTimers.IsDue(0, 100) && !ClientTimers.IsDue(101, 100), "wall and other finish timers include exact boundary but not unset values");
        var gesture = new GestureOwnership();
        gesture.Begin(true); gesture.Move(100); Check(!gesture.CanMove && !gesture.End(), "UI-origin gesture never pans or selects world");
        gesture.Begin(false); gesture.Move(9); Check(gesture.CanMove && !gesture.End(), "drag cannot also select world");
        gesture.Begin(false); gesture.AddPointer(true); Check(!gesture.CanMove && !gesture.End(), "second UI pointer cancels world gesture");
        gesture.Begin(false); gesture.AddPointer(false); Check(gesture.CanMove && !gesture.End(), "pinch release cannot select world");
        gesture.Begin(false); Check(gesture.End(), "unmoved world tap selects");
        var queue = new SerialRequestQueue();
        var release = new TaskCompletionSource<bool>();
        var order = new List<int>();
        var first = queue.Run(async ct => { order.Add(1); await release.Task; return 1; });
        var second = queue.Run(ct => { order.Add(2); return Task.FromResult(2); });
        Check(order.Count == 1, "only one request executes at a time");
        release.SetResult(true); await Task.WhenAll(first, second);
        Check(order.Count == 2 && order[1] == 2, "queued request executes after first completes");
        var pending = new TaskCompletionSource<bool>();
        var late = queue.Run(async ct => { await pending.Task; return 3; });
        var waiting = queue.Run(ct => Task.FromResult(4));
        queue.Dispose(); pending.SetResult(true);
        try { await late; Check(false, "late completion cancelled"); } catch (OperationCanceledException) { Check(true, "late completion cancelled"); }
        try { await waiting; Check(false, "queued request cancelled"); } catch (OperationCanceledException) { Check(true, "queued request cancelled"); }
        try { await queue.Run(ct => Task.FromResult(5)); Check(false, "disposed queue rejects work"); } catch (OperationCanceledException) { Check(true, "disposed queue rejects work"); }
        Check(RequestPolicy.IsReadOnly("get_state") && RequestPolicy.IsReadOnly("world_map") && !RequestPolicy.IsReadOnly("dialogue_choose") && !RequestPolicy.IsReadOnly("hero_equip"), "only read RPCs omit mutation identifiers");
        string journalText = null;
        var journal = new MutationJournal(null, value => journalText = value);
        var mutation = journal.Begin("hero_equip", "hero:gear", id => "body:" + id);
        Check(Guid.TryParse(mutation.OperationId, out _) && journalText != null, "mutation saved before transport with UUID");
        var restarted = new MutationJournal(journalText, value => journalText = value);
        var retry = restarted.Begin("hero_equip", "hero:gear", id => throw new Exception("must not create replacement payload"));
        Check(retry.OperationId == mutation.OperationId && retry.Payload == mutation.Payload, "restart retries exact pending payload and operation ID");
        try { restarted.Begin("hero_skill", "hero", id => id); Check(false, "different mutation blocked while pending"); }
        catch (InvalidOperationException) { Check(true, "different mutation blocked while pending"); }
        restarted.Complete(); Check(journalText == "" && restarted.Pending == null, "confirmed response clears persisted mutation");
        Console.WriteLine(passed + " client core checks passed (no Unity runtime). ");
        SyntaxChecks.Run();
        VisualRulesChecks.Run();
    }
}
#endif
