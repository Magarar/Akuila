using System;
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
/// 天启饥荒 — 1费技能牌。
/// 给予敌人3层虚弱。消耗。
/// </summary>
[RegisterCard(typeof(AkuilaCardPool))]
public class Famine : ModCardTemplate
{
    public Famine()
        : base(1, CardType.Skill, CardRarity.Common, TargetType.AnyEnemy)
    {
    }

    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"res://Akuila123/images/card_portraits/{GetType().Name}.png"
    );

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("Weak", 3m),
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, nameof(cardPlay.Target));

        var amount = (int)DynamicVars["Weak"].BaseValue;
        _ = await PowerCmd.Apply<WeakPower>(
            choiceContext, cardPlay.Target, amount, Owner.Creature, this
        );
    }

    protected override void OnUpgrade()
    {
        // 虚弱 3 → 4
        DynamicVars["Weak"].UpgradeValueBy(1);
    }
}
