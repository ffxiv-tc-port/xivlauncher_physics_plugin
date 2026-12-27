> 本插件已於 2026-12 退役，不再更新。

# High FPS Physics Fix

[ItsLunaYup/xivlauncher_physics_plugin](https://github.com/ItsLunaYup/xivlauncher_physics_plugin) 的台服移植版。
把布料、頭髮等物理效果的更新頻率限制在設定的「物理效果 FPS」（預設 60），緩解高 FPS 下物理效果異常的問題。

## 使用

- `/physics`：開關設定視窗（可調整「物理效果 FPS」）
- `/physics on` 啟用物理效果修正
- `/physics off` 停用物理效果修正
- `/physics t` 切換開關

為避免造成問題（或版本更新後行為改變），插件啟動時預設為**停用**，可在設定視窗開啟「啟動時啟用」。
過場動畫中可能出現短暫的顯示異常，若遇到問題請停用本插件。

## 台服版的修改

台服相容性修正（Dalamud 版本、繁中翻譯），功能與上游相同；另外修了幾個上游的問題：

- 已啟用時再下 `/physics on`（或開了「啟動時啟用」再下）不會再讓物理效果整個停住
- 遊戲改版找不到物理函式時，設定視窗與指令會明白說明「無法使用」，不再看起來可以按卻沒反應
- 改用不受系統時間調整影響的計時；久未啟用後第一次啟用不再卡一下
- 設定檔的「物理效果 FPS」被手改成 0、負數或非數字時，改用預設值 60，不會卡死遊戲
- 設定視窗大小跟著內容與字級走；拖動「物理效果 FPS」滑桿時只在放開後存檔一次

## 安裝

`/xlsettings` 開「Dalamud 設定」→「試驗性功能」→「第三方插件倉庫」，加入 `https://raw.githubusercontent.com/ffxiv-tc-port/DalamudPluginsTC/main/repo.json` 並啟用、儲存，再到「插件管理員」（`/xlplugins`）安裝；同一個插件只裝這裡的版本，不要同時裝上游版。

原作者：[ItsLunaYup](https://github.com/ItsLunaYup)

授權：上游未附授權。
