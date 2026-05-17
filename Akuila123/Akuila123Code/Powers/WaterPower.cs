using System;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Akuila123.Akuila123Code.Powers;

/// <summary>
/// 无尽圣泉 — 标记能力。临时生成的能力牌进入战斗时自动减费。
/// </summary>
[RegisterPower]
public class WaterPower : ModPowerTemplate
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    public override PowerInstanceType InstanceType => PowerInstanceType.None;

    public override PowerAssetProfile AssetProfile => new(
        IconPath: $"res://Akuila123/images/powers/{GetType().Name}.png",
        BigIconPath: $"res://Akuila123/images/powers/big/{GetType().Name}.png"
    );

    /// <summary>
    /// 临时生成的能力牌进入战斗时，若为能力牌则费用永久-1（本场战斗）。
    /// </summary>
    public override Task AfterCardGeneratedForCombat(CardModel card, Player? creator)
    {
        if (card?.Type != CardType.Power)
            return Task.CompletedTask;
        if (creator?.Creature != Owner)
            return Task.CompletedTask;

        card.EnergyCost.AddThisCombat(-1);
        return Task.CompletedTask;
    }
}
