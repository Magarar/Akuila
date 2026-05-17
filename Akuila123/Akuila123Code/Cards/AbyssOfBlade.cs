using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Akuila123.Akuila123Code.CardPools;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Cards;
using PersonalMod.Debu999PersonalModCode.Powers;
using PersonalMod.PersonalModCode.CardKeywords;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Akuila123.Akuila123Code.Cards;

/// <summary>
/// 天剑深渊 — 2费技能牌，稀有。
/// 触发你所有次数吟唱能力。消耗。
/// 升级：1费。
/// </summary>
[RegisterCard(typeof(AkuilaCardPool))]
public class AbyssOfBlade : ModCardTemplate
{
    public AbyssOfBlade()
        : base(2, CardType.Skill, CardRarity.Rare, TargetType.Self)
    {
    }

    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"res://Akuila123/images/card_portraits/{GetType().Name}.png"
    );

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];
    
    protected override IEnumerable<string> RegisteredKeywordIds => [ MyKeywords.Chant];


    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 1. 收集玩家身上所有 ChantPower 类型的吟唱能力
        var chantPowers = Owner.Creature.Powers
            .OfType<ChantPower>()
            .Where(p => p.Amount > 0)
            .ToList();

        if (chantPowers.Count == 0)
            return;

        // 2. 逐个触发所有次数（每层吟唱计数触发一次）
        foreach (var chant in chantPowers)
        {
            while (chant.Amount > 0)
            {
                await chant.TriggerChant(choiceContext);
            }
        }
    }

    protected override void OnUpgrade()
    {
        EnergyCost.SetCustomBaseCost(1); // 2 → 1
    }
}
