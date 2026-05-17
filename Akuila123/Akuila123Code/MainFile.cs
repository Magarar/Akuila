using System.Reflection;
using Akuila123.Akuila123Code.Cards;
using Godot;
using HarmonyLib;
using Akuila123.Akuila123Code.Characters;
using Akuila123.Akuila123Code.Extensions;
using Akuila123.Akuila123Code.Relics;
using MegaCrit.Sts2.Core.Modding;
using STS2RitsuLib;
using STS2RitsuLib.Interop;

namespace Akuila123.Akuila123Code;

[ModInitializer(nameof(Initialize))]
public partial class MainFile : Node
{
    public const string ModId = "Akuila123"; //Used for resource filepath
    public const string ResPath = $"res://{ModId}";

    public static MegaCrit.Sts2.Core.Logging.Logger Logger { get; } = new(ModId, MegaCrit.Sts2.Core.Logging.LogType.Generic);

    public static void Initialize()
    {
        var assembly = Assembly.GetExecutingAssembly();
        RitsuLibFramework.EnsureGodotScriptsRegistered(assembly, Logger);
        // 自动注册内容（通过 [RegisterCharacter] 等属性发现）
        ModTypeDiscoveryHub.RegisterModAssembly(ModId, assembly);

        // 初始化 Harmony 补丁
        new Harmony(ModId).PatchAll(assembly);

        // 初始化能力牌追踪系统
        PowerTracker.Initialize();

        // 初始化天晶授予追踪系统
        CrystalAwardTracker.Initialize();
        
        RitsuLibFramework.RegisterArchaicToothTranscendenceMapping<IllusoryMirror,Ban>();
        
        RitsuLibFramework.RegisterTouchOfOrobasRefinementMapping<Aquarius, FantasyAquarius>();
    }
}
