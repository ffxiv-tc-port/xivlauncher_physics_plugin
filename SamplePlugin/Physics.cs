using System;
using System.Diagnostics;
using Dalamud.Game;
using Dalamud.Hooking;
using Dalamud.Utility.Signatures;
using Dalamud.Plugin.Services;

namespace HighFpsPhysicsPlugin;

internal class Physics : IDisposable
{
    private const float DefaultFps = 60f;
    private const float MinFps = 1f;
    private const float MaxFps = 240f;

    public const string UnavailableMessage = "找不到物理函式（可能是遊戲改版），物理效果修正無法使用。";

    private readonly IFramework _framework;
    //Client::Graphics::Physics::BoneSimulator_Update
    [Signature("40 55 53 56 41 57 48 8D AC 24 ?? ?? ?? ?? 48 81 EC ?? ?? ?? ?? 44 0F 29 94 24", DetourName = nameof(PhysicsSkip))]
    private readonly Hook<PhysicsSkipDelegate>? _physicsSkipHook = null!;

    // detour 可能在 Dispose 之後才讀到(工作執行緒已進入 detour 時 hook 才被停用);
    // Hook.Original 在 Dispose 後會擲例外,這份委派指向 Reloaded 的跳板,停用後仍可呼叫。
    private readonly PhysicsSkipDelegate? _original;

    // 單調時鐘的起點;時間片一律用相對它的 TimeSpan ticks,牆上時鐘倒退不影響。
    private readonly long _clockOrigin = Stopwatch.GetTimestamp();

    private TimeSlice _currentSlice;
    private bool _executePhysics = false;
    private long _expectedFrameTime;

    // 只在建構子(訂閱前)與框架執行緒讀寫。
    private bool _subscribed;

    public Physics(IFramework framework)
    {
        Service.GameInteropProvider.InitializeFromAttributes(this);
        _framework = framework;
        _original = _physicsSkipHook?.Original;

        RecalculateExpectedFrametime();
        _currentSlice = new(NowTicks(), _expectedFrameTime);

        if (_physicsSkipHook == null)
        {
            Service.Log.Information(
                "[HighFPSPhysics] 找不到物理函式（特徵碼對不上，可能是遊戲改版），物理效果修正停用。");
            return;
        }

        if (Service.Settings.EnableOnStartup)
        {
            _physicsSkipHook.Enable();
            Subscribe();
        }
    }

    private delegate void PhysicsSkipDelegate(nint a1, nint a2);

    /// <summary>特徵碼有找到、可以啟用。false 時所有啟用路徑都不訂閱。</summary>
    public bool IsAvailable => _physicsSkipHook != null;

    public void Disable()
    {
        Chat.Print("已停用物理效果修正。");
        _physicsSkipHook?.Disable();
        Unsubscribe();
    }

    public void Dispose()
    {
        Unsubscribe();
        _physicsSkipHook?.Dispose();
    }

    public void Enable()
    {
        if (_physicsSkipHook == null)
        {
            Chat.Print(UnavailableMessage);
            return;
        }

        Chat.Print("已啟用物理效果修正。");
        _physicsSkipHook.Enable();
        Subscribe();
    }

    public bool GetStatus()
    {
        return _physicsSkipHook?.IsEnabled ?? false;
    }

    public void RecalculateExpectedFrametime()
    {
        // 設定檔可被手改成 0、負數或 NaN;不夾值的話每幀的追趕迴圈不會結束。
        var fps = Service.Settings.TargetFPS;
        if (!float.IsFinite(fps))
            fps = DefaultFps;
        fps = Math.Clamp(fps, MinFps, MaxFps);
        _expectedFrameTime = (long)(TimeSpan.TicksPerSecond / (double)fps);
    }

    private long NowTicks() => Stopwatch.GetElapsedTime(_clockOrigin).Ticks;

    private void Subscribe()
    {
        if (_subscribed)
            return;

        // 時間片從現在起算,不補沒訂閱那段時間的片。
        _currentSlice = new(NowTicks(), _expectedFrameTime);
        _framework.Update += Framework_Update;
        _subscribed = true;
    }

    private void Unsubscribe()
    {
        if (!_subscribed)
            return;

        _framework.Update -= Framework_Update;
        _subscribed = false;
    }

    private void Framework_Update(IFramework framework)
    {
        var currentTick = NowTicks();
        while (currentTick > _currentSlice!.EndTick)
        {
            _currentSlice.Update(_expectedFrameTime);
        }

        _executePhysics = _currentSlice.ShouldRunPhysics();
    }

    private void PhysicsSkip(nint a1, nint a2)
    {
        if (_executePhysics)
        {
            _original!(a1, a2);
        }
    }

    private record TimeSlice
    {
        public TimeSlice(long startTick, long sliceLength)
        {
            _startTick = startTick;
            _sliceLength = sliceLength;
        }

        private long _sliceLength;
        private long _startTick;
        private bool _ranPhysics;
        public long EndTick => _startTick + _sliceLength;

        public void Update(long sliceLength)
        {
            _startTick = EndTick + 1;
            _sliceLength = sliceLength;
            _ranPhysics = false;
        }

        public bool ShouldRunPhysics()
        {
            if (_ranPhysics) return false;
            _ranPhysics = true;
            return true;
        }
    }
}
