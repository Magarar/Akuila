using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Akuila123.Akuila123Code.Powers;

/// <summary>
/// 彩虹冰饮 — 存储被移除的 Buff 信息，在回合结束时重新施加。
/// </summary>
[RegisterPower]
public class IceDrinkPower : ModPowerTemplate
{
    /// <summary>
    /// 静态存储等待恢复的 Buff 数据（克隆 + 原始计数）。
    /// </summary>
    private static List<(PowerModel Clone, decimal Amount)> _pendingBuffs = new();

    /// <summary>
    /// 由 IceDrink 卡牌在移除 Buff 后调用，将数据传入。
    /// </summary>
    public static void StorePendingBuffs(List<(PowerModel Clone, decimal Amount)> buffs)
    {
        _pendingBuffs = buffs;
    }

    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    public override PowerInstanceType InstanceType => PowerInstanceType.None;

    public override PowerAssetProfile AssetProfile => new(
        IconPath: $"res://Akuila123/images/powers/{GetType().Name}.png",
        BigIconPath: $"res://Akuila123/images/powers/big/{GetType().Name}.png"
    );

    /// <summary>
    /// 玩家回合结束时，恢复所有被移除的 Buff。
    /// </summary>
    public override async Task AfterTurnEnd(PlayerChoiceContext choiceContext, CombatSide side)
    {
        // 只响应自身所属阵营的回合结束（玩家回合）
        if (side != Owner.Side)
            return;

        if (_pendingBuffs.Count == 0)
            return;

        foreach (var (clone, amount) in _pendingBuffs)
        {
            await PowerCmd.Apply(choiceContext, clone, Owner, amount, Owner, null, false);
        }

        _pendingBuffs.Clear();
        
        await PowerCmd.Remove(this);
    }
}
