using System;
using System.Numerics;
using Dalamud.Interface.Windowing;
using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Utility;

namespace HighFpsPhysicsPlugin;

internal class ConfigurationWindow : Window
{
    private static readonly Vector4 Green = new(0.0f, 1.0f, 0.0f, 1.0f);
    private static readonly Vector4 Orange = new(1.0f, 165.0f / 255.0f, 0.0f, 1.0f);
    private static readonly Vector4 Red = new(1.0f, 0.0f, 0.0f, 1.0f);

    public ConfigurationWindow() : base("High FPS Physics Fix - 設定")
    {
        // 大小跟著內容走:固定像素上限在字放大(字型設定而非 GlobalScale)時會切掉內容。
        Flags |= ImGuiWindowFlags.AlwaysAutoResize;
    }

    public override void Draw()
    {
        ImGui.TextColored(Orange, "本插件可能會在過場動畫中造成短暫的顯示異常");
        ImGui.TextColored(Orange, "若遇到問題，請停用本插件");

        ImGuiHelpers.ScaledDummy(15.0f);

        if (ImGui.Checkbox("啟動時啟用", ref Service.Settings.EnableOnStartup))
        {
            Service.Settings.Save();
        }

        ImGuiHelpers.ScaledDummy(15.0f);

        if (!Service.PhysicsModification.IsAvailable)
        {
            ImGui.TextColored(Red, Physics.UnavailableMessage);
        }
        else
        {
            DrawToggle();
        }

        var target_fps = Service.Settings.TargetFPS;
        if (ImGui.SliderFloat("物理效果 FPS", ref target_fps, 1, 120))
        {
            Service.Settings.TargetFPS = Math.Clamp(target_fps, 1, 240);
            Service.PhysicsModification.RecalculateExpectedFrametime();
        }

        // 拖動期間只改記憶體,放開才寫檔(存檔是同步寫入)。
        if (ImGui.IsItemDeactivatedAfterEdit())
        {
            Service.Settings.Save();
        }

        if (ImGui.IsItemHovered())
        {
            ImGui.SetTooltip("設定物理效果的目標 FPS，預設為 60。\nCtrl＋點擊可直接輸入數值，最高 240。");
        }
    }

    private static void DrawToggle()
    {
        ImGui.Text("High FPS 修正目前為");
        ImGui.SameLine();

        var enabled = Service.PhysicsModification.GetStatus();
        ImGui.TextColored(enabled ? Green : Red, enabled ? "已啟用" : "已停用");

        var buttonSize = new Vector2(75.0f * ImGui.GetFontSize() / 16.0f, 0);
        if (enabled)
        {
            if (ImGui.Button("停用", buttonSize))
            {
                Service.PhysicsModification.Disable();
            }
        }
        else
        {
            if (ImGui.Button("啟用", buttonSize))
            {
                Service.PhysicsModification.Enable();
            }
        }
    }
}
