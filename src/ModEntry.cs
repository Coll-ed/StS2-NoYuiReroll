using System;
using System.Reflection;
using HarmonyLib;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Modding;

namespace NoYuiReroll;

/// <summary>
///     关掉 YUICore 给先古之民（Neow）遗物选项加的重骰箭头。
///
///     依据（反编译 3747562679\YUICore.dll）：
///       · YuiExtra.Patches.RerollButtons.AddNeowButton —— 给 NEventOptionButton 挂 YuiReroll 按钮
///         （图标 res://YUIExtra/images/ui/reroll_arrows.png）
///       · YuiExtra.Patches.NeowReroll.Available(neow, index) —— 按钮是否出现 / 重骰是否生效的唯一闸门
///       · YuiExtra.Settings.YuiExtraSettingsData —— 没有任何 reroll 开关（只有 CardFxPercent 等 9 项）
///     所以这里在运行期用 Harmony：Available 恒定返回 false（按钮不建、路线也走不通），
///     另外把 AddNeowButton 直接跳过（双保险）。不改 YUICore 文件本身。
/// </summary>
[ModInitializer("Initialize")]
public static class ModEntry
{
    internal const string ModId = "NoYuiReroll";

    internal static Logger Logger { get; } = new Logger(ModId, (LogType)0);

    private static bool _done;
    private static Harmony? _harmony;

    public static void Initialize()
    {
        Logger.Info($"[{ModId}] loaded v{typeof(ModEntry).Assembly.GetName().Version} — 目标：关掉 YUI 的先古遗物重骰。", 1);
        foreach (Assembly asm in AppDomain.CurrentDomain.GetAssemblies()) TryPatch(asm);
        AppDomain.CurrentDomain.AssemblyLoad += OnAssemblyLoad;
        if (!_done) Logger.Info("[NoYuiReroll] YUICore 尚未加载，等它加载时再打补丁。", 1);
    }

    private static void OnAssemblyLoad(object? sender, AssemblyLoadEventArgs args) => TryPatch(args.LoadedAssembly);

    private static void TryPatch(Assembly asm)
    {
        if (_done) return;
        Type? reroll;
        try { reroll = asm.GetType("YuiExtra.Patches.NeowReroll", throwOnError: false); }
        catch { return; }
        if (reroll == null) return;

        try
        {
            _harmony ??= new Harmony(ModId);

            MethodInfo? available = reroll.GetMethod("Available", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
            if (available == null)
            {
                Logger.Error("[NoYuiReroll] 找到了 YuiExtra.Patches.NeowReroll 但没有 Available 方法 —— YUICore 可能改版了，补丁未生效。", 1);
                return;
            }
            MethodInfo block = typeof(ModEntry).GetMethod(nameof(BlockAvailable), BindingFlags.Static | BindingFlags.NonPublic)!;
            _harmony.Patch(available, prefix: new HarmonyMethod(block));

            Type? buttons = asm.GetType("YuiExtra.Patches.RerollButtons", throwOnError: false);
            MethodInfo? addNeow = buttons?.GetMethod("AddNeowButton", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
            if (addNeow != null)
            {
                MethodInfo skip = typeof(ModEntry).GetMethod(nameof(Skip), BindingFlags.Static | BindingFlags.NonPublic)!;
                _harmony.Patch(addNeow, prefix: new HarmonyMethod(skip));
            }

            _done = true;
            Logger.Info($"[NoYuiReroll] 已拦截 YuiExtra.Patches.NeowReroll.Available → 恒定 false{(addNeow != null ? "，并跳过 RerollButtons.AddNeowButton" : "")}。先古遗物选项不再出现重骰箭头。", 1);
        }
        catch (Exception ex)
        {
            Logger.Error($"[NoYuiReroll] 打补丁失败（游戏照常，重骰仍在）: {ex}", 1);
        }
    }

    private static bool BlockAvailable(ref bool __result)
    {
        __result = false;
        return false;
    }

    private static bool Skip() => false;
}
