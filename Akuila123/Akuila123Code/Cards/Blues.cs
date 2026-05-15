using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Akuila123.Akuila123Code.CardPools;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Cards;
using PersonalMod.Debu999PersonalModCode.Powers;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Akuila123.Akuila123Code.Cards;

/// <summary>
/// 湛碧之女 — 1费技能牌。
/// 发动所有吟唱能力一次。消耗。
/// </summary>
[RegisterCard(typeof(AkuilaCardPool))]
public class Blues : ModCardTemplate
{
    public Blues()
        : base(1, CardType.Skill, CardRarity.Common, TargetType.Self)
    {
    }

    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"res://Akuila123/images/card_portraits/{GetType().Name}.png"
    );

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 获取玩家身上所有 ChantPower，每个触发一次
        var chantPowers = Owner.Creature.Powers
            .OfType<ChantPower>()
            .ToList();

        foreach (var chant in chantPowers)
        {
            await chant.TriggerChant(choiceContext);
        }
    }

    protected override void OnUpgrade()
    {
        // 移除消耗
        CardCmd.RemoveKeyword(this, CardKeyword.Exhaust);
    }
}
