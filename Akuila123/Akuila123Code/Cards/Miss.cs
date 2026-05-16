using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Akuila123.Akuila123Code.CardPools;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Akuila123.Akuila123Code.Cards;

/// <summary>
/// 穿越风雪的思念 — 1费技能牌。
/// 抽3张牌，移除左数第一个Buff。
/// 升级：抽4张牌。
/// </summary>
[RegisterCard(typeof(AkuilaCardPool))]
public class Miss : ModCardTemplate
{
    public Miss()
        : base(1, CardType.Skill, CardRarity.Common, TargetType.Self)
    {
    }

    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"res://Akuila123/images/card_portraits/{GetType().Name}.png"
    );

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new CardsVar(3),
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 1. 抽牌
        var drawCount = DynamicVars.Cards.BaseValue;
        _ = await CardPileCmd.Draw(choiceContext, drawCount, Owner);

        // 2. 移除左数第一个Buff（第一个 PowerType.Buff 的能力）
        var firstBuff = Owner.Creature.Powers
            .FirstOrDefault(p => p.Type == PowerType.Buff);

        if (firstBuff != null)
        {
            // 优先尝试 ModPowerTemplate 的移除方法，
            // 回退为置零 Amount（对于 Counter 类能力会自然失效）
            if (firstBuff is PowerModel modPower)
            {
                await PowerCmd.Remove(modPower);
            }
            else
            {
                firstBuff.SetAmount(0);
            }
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Cards.UpgradeValueBy(1);
    }
}
