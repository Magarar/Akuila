using System.Collections.Generic;
using System.Threading.Tasks;
using Akuila123.Akuila123Code.CardPools;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Powers;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Akuila123.Akuila123Code.Cards;

/// <summary>
/// 永恒花园的甘露 — 0费技能牌，消耗。
/// 移除所有的易伤和虚弱。抽2张牌，获得1点能量。
/// 升级：抽3张牌，获得2点能量。
/// </summary>
[RegisterCard(typeof(AkuilaCardPool))]
public class Garden : ModCardTemplate
{
    public Garden()
        : base(0, CardType.Skill, CardRarity.Rare, TargetType.Self)
    {
    }

    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"res://Akuila123/images/card_portraits/{GetType().Name}.png"
    );

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new CardsVar(2),
        new EnergyVar(1)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 移除易伤
        await PowerCmd.Remove<VulnerablePower>(Owner.Creature);

        // 移除虚弱
        await PowerCmd.Remove<WeakPower>(Owner.Creature);

        // 抽牌
        var drawCount = DynamicVars.Cards.BaseValue;
        _ = await CardPileCmd.Draw(choiceContext, drawCount, Owner);

        // 获得能量
        var energyAmount = (int)DynamicVars.Energy.BaseValue;
        await PlayerCmd.GainEnergy(energyAmount, Owner);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Cards.UpgradeValueBy(1);  // 2 → 3
        DynamicVars.Energy.UpgradeValueBy(1); // 1 → 2
    }
}
