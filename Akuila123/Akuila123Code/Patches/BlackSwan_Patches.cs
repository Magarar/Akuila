using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Akuila123.Akuila123Code.Powers;
using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using PersonalMod.Debu999PersonalModCode.Extensions;
using PersonalMod.Debu999PersonalModCode.Powers;

namespace Akuila123.Akuila123Code.Patches;

/// <summary>
/// 记录谢幕曲能力的初始吟唱计数。
/// Hook：Apply(PlayerChoiceContext, PowerModel power, Creature target, Decimal amount, Creature? applier, CardModel? cardSource, bool silent)
/// </summary>
[HarmonyPatch(typeof(PowerCmd), nameof(PowerCmd.Apply), new Type[]
{
    typeof(PlayerChoiceContext), typeof(PowerModel), typeof(Creature),
    typeof(decimal), typeof(Creature), typeof(CardModel), typeof(bool)
})]
public static class PowerCmd_Apply_Track_Patch
{
    [HarmonyPostfix]
    private static void Track(PowerModel power, decimal amount)
    {
        if (power is IRemovablePower)
            ChantTracker.Record(power.GetType(), (int)amount);
    }
}

/// <summary>
/// 当谢幕曲能力被移除时，若所有者有 BlackSwanPower 则重新施加。
/// Hook：Remove(PowerModel? power)
/// </summary>
[HarmonyPatch(typeof(PowerCmd), nameof(PowerCmd.Remove), new Type[] { typeof(PowerModel) })]
public static class PowerCmd_Remove_BlackSwan_Patch
{
    [HarmonyPostfix]
    private static void Resurrect(PowerModel power)
    {
        if (power is not IRemovablePower)
            return;

        var owner = power.Owner;
        if (owner == null)
            return;

        if (!owner.HasPower<BlackSwanPower>())
            return;

        var chantCount = ChantTracker.Get(power.GetType());

        // 创建可变副本并通过非泛型 Apply 重新施加
        var clone = (PowerModel)power.MutableClone();
        var ctx = new ThrowingPlayerChoiceContext();
        _ = PowerCmd.Apply(ctx, clone, owner, (decimal)chantCount, owner, null, false);
    }
}

/// <summary>
/// 谢幕曲能力初始吟唱计数追踪器。
/// </summary>
internal static class ChantTracker
{
    private static readonly Dictionary<Type, int> _counts = new();

    public static void Record(Type type, int amount)
    {
        _counts[type] = amount;
    }

    public static int Get(Type type)
    {
        return _counts.TryGetValue(type, out var saved) ? saved : 2;
    }
}
