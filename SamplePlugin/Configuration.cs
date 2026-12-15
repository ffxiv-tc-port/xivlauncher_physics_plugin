using Dalamud.Configuration;
using Dalamud.Plugin;
using System;

namespace HighFpsPhysicsPlugin;

[Serializable]
public class Configuration : IPluginConfiguration
{
    public bool EnableOnStartup = false;
    private IDalamudPluginInterface? pluginInterface;

    // 設定檔可被手改成 0、負數或 NaN;不夾值的話物理修正每幀的追趕迴圈不會結束(遊戲卡死)。
    public float TargetFPS
    {
        get => targetFps;
        set => targetFps = float.IsFinite(value) ? Math.Clamp(value, 1f, 240f) : 60f;
    }
    private float targetFps = 60f;

    public int Version { get; set; } = 2;

    public void Initialize(IDalamudPluginInterface pluginInterface) => this.pluginInterface = pluginInterface;

    public void Save() => this.pluginInterface!.SavePluginConfig(this);
}