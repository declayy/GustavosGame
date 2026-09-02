using System;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using GustavosGame.Client;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UIElements;

public sealed class ClientLifecycleTests
{
    const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;
    GameObject host;
    Component game;

    [SetUp]
    public void SetUp()
    {
        // Inactive objects never run Start, so these tests cannot authenticate or touch saved identity.
        host = new GameObject("client-unit-test"); host.SetActive(false);
        game = host.AddComponent(RuntimeType("GustavosGame.Client.Base3D"));
    }

    [TearDown]
    public void TearDown() { UnityEngine.Object.DestroyImmediate(host); }

    static Type RuntimeType(string name) => AppDomain.CurrentDomain.GetAssemblies().Select(a => a.GetType(name)).First(t => t != null);
    static void Set(object target, string field, object value) => target.GetType().GetField(field, Private).SetValue(target, value);
    static object Get(object target, string field) => target.GetType().GetField(field, Private).GetValue(target);
    static object Call(object target, string method, params object[] args) => target.GetType().GetMethod(method, Private).Invoke(target, args);
    static object Json(string json) => RuntimeType("Newtonsoft.Json.Linq.JObject").GetMethod("Parse", new[] { typeof(string) }).Invoke(null, new object[] { json });

    [Test]
    public void WallTimerAloneRequestsRefreshAtBoundary()
    {
        long now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        Set(game, "_serverState", Json("{\"wallFinishUnix\":" + now + "}"));
        Assert.That(Call(game, "AnyBuildDue"), Is.True);
        Set(game, "_serverState", Json("{\"wallFinishUnix\":0}"));
        Assert.That(Call(game, "AnyBuildDue"), Is.False);
    }

    [Test]
    public void LowerRevisionCannotReplaceLoadedState()
    {
        // Empty buildings avoid scene generation; this tests the actual ApplyState entry point.
        Set(game, "_serverState", Json("{\"revision\":9,\"buildings\":[],\"tokens\":10}"));
        Call(game, "ApplyState", "{\"revision\":10,\"buildings\":[],\"tokens\":8}", -1);
        var accepted = Get(game, "_serverState");
        Call(game, "ApplyState", "{\"revision\":9,\"buildings\":[],\"tokens\":10}", -1);
        Assert.That(Get(game, "_serverState"), Is.SameAs(accepted));
    }

    [Test]
    public void ChatRefreshKeepsInputAndUnchangedMessageElements()
    {
        var ui = host.AddComponent(RuntimeType("GustavosGame.Client.ModernUI"));
        var input = new TextField { value = "unfinished draft" };
        var scroll = new ScrollView();
        Set(ui, "_game", game); Set(ui, "_chatInput", input); Set(ui, "_chatScroll", scroll);
        Set(ui, "_chatConnection", new Label()); Set(ui, "_chatSend", new Button());
        Call(ui, "RefreshChatMessages");
        var firstMessageElement = scroll.contentContainer[0];
        Call(ui, "RefreshChatMessages");
        Assert.That(Get(ui, "_chatInput"), Is.SameAs(input));
        Assert.That(input.value, Is.EqualTo("unfinished draft"));
        Assert.That(scroll.contentContainer[0], Is.SameAs(firstMessageElement));
    }

    [Test]
    public void DisabledUiReleasesWorldInputBlock()
    {
        var ui = host.AddComponent(RuntimeType("GustavosGame.Client.ModernUI"));
        Set(ui, "_game", game);
        game.GetType().GetField("UiModalOpen").SetValue(game, true);
        Call(ui, "OnDisable");
        Assert.That(game.GetType().GetField("UiModalOpen").GetValue(game), Is.False);
    }

    [Test]
    public async Task DisposedQueueDoesNotPublishLateTransportResponse()
    {
        var queue = new SerialRequestQueue();
        var transport = new TaskCompletionSource<int>();
        var request = queue.Run(_ => transport.Task);
        queue.Dispose(); transport.SetResult(42);
        try { await request; Assert.Fail("Disposed scene accepted a late result."); }
        catch (OperationCanceledException) { }
    }

    [Test]
    public void TouchThatStartsInUiNeverSelectsOrPansWorld()
    {
        var gesture = new GestureOwnership();
        gesture.Begin(true); gesture.Move(200); gesture.AddPointer(false);
        Assert.That(gesture.CanMove, Is.False); Assert.That(gesture.End(), Is.False);
    }

    [Test]
    public void SpriteFacingPreservesCameraRightAndDoesNotMirrorArt()
    {
        var type = game.GetType();
        var facing = (Quaternion)type.GetField("IsoFacing", BindingFlags.Static | BindingFlags.NonPublic).GetValue(null);
        var camera = Quaternion.Euler(30f, -45f, 0f);
        Assert.That(Vector3.Dot(facing * Vector3.right, camera * Vector3.right), Is.GreaterThan(.9999f));
        Assert.That(Vector3.Dot(facing * Vector3.up, camera * Vector3.up), Is.GreaterThan(.9999f));
    }

    [Test]
    public void CameraUpdateLocksYawWhileProductionSpritesAreActive()
    {
        var camera = host.AddComponent<Camera>();
        Set(game, "_cam", camera);
        Set(game, "_yaw", 123f);
        var mode = game.GetType().GetField("Use2DBuildings", BindingFlags.Public | BindingFlags.Static);
        bool previous = (bool)mode.GetValue(null);
        try
        {
            mode.SetValue(null, true);
            Call(game, "UpdateCamera");
            Assert.That((float)Get(game, "_yaw"), Is.EqualTo(-45f));
        }
        finally { mode.SetValue(null, previous); }
    }
}
