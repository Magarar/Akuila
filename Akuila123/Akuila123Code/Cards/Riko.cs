using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Akuila123.Akuila123Code.CardPools;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.ValueProps;
using PersonalMod.Debu999PersonalModCode.Extensions;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Akuila123.Akuila123Code.Cards;

/// <summary>
/// 活力之瓶 — 1费攻击牌，稀有。
/// 造成10点伤害。能力层数变化时，无论这张牌在哪，将这张牌加入手牌。
/// 升级：造成16点伤害。
/// </summary>
[RegisterCard(typeof(AkuilaCardPool))]
public class Riko : ModCardTemplate
{
    public Riko()
        : base(1, CardType.Attack, CardRarity.Ancient, TargetType.AnyEnemy)
    {
    }

    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"res://Akuila123/images/card_portraits/{GetType().Name}.png"
    );

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(10m, ValueProp.Move),
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, nameof(cardPlay.Target));

        _ = await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this)
            .Targeting(cardPlay.Target)
            .WithHitFx("vfx/vfx_attack_slash", tmpSfx: "blunt_attack.mp3")
            .Execute(choiceContext);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(6); // 10 → 16
    }

    public override async Task AfterPowerAmountChanged(
        PlayerChoiceContext choiceContext,
        PowerModel power,
        Decimal amount,
        Creature? applier,
        CardModel? cardSource)
    {
        await TryReturnToHand();
    }
    
    /// <summary>
    /// 能力层数变化时（己方受到），将这张牌加入手牌。
    /// </summary>
    // public override async Task AfterModifyingPowerAmountReceived(PowerModel power)
    // {
    //     await TryReturnToHand();
    // }
    //
    // /// <summary>
    // /// 能力层数变化时（己方施加），将这张牌加入手牌。
    // /// </summary>
    // public override async Task AfterModifyingPowerAmountGiven(PowerModel power)
    // {
    //     await TryReturnToHand();
    // }

    private async Task TryReturnToHand()
    {
        if (Owner == null)
            return;

        var combatState = Owner.Creature?.CombatState;
        if (combatState == null)
            return;

        // 检查是否已在手牌中，避免重复
        var handPile = PileType.Hand.GetPile(Owner);
        if (handPile?.Cards.Contains(this) == true)
            return;

        // 无论这张牌在哪个牌堆，将其加入手牌
        await CardPileCmd.Add(this, PileType.Hand);
    }
}
