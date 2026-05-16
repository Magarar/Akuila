using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Akuila123.Akuila123Code.CardPools;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Cards;
using PersonalMod.Debu999PersonalModCode.Powers;
using PersonalMod.PersonalModCode.CardKeywords;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Akuila123.Akuila123Code.Cards;

/// <summary>
/// 希露的小小心愿 — 1费技能牌。
/// 消耗。翻倍你所有的吟唱能力计数。
/// 升级：移除消耗。
/// </summary>
[RegisterCard(typeof(AkuilaCardPool))]
public class Wish : ModCardTemplate
{
    public Wish()
        : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
    }

    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"res://Akuila123/images/card_portraits/{GetType().Name}.png"
    );

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override IEnumerable<string> RegisteredKeywordIds => [MyKeywords.Chant];

    protected override Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 获取玩家身上所有 ChantPower，每个计数翻倍
        var chantPowers = Owner.Creature.Powers
            .OfType<ChantPower>()
            .ToList();

        foreach (var chant in chantPowers)
        {
            chant.SetAmount(chant.Amount * 2);
        }

        return Task.CompletedTask;
    }

    protected override void OnUpgrade()
    {
        // 移除消耗
        CardCmd.RemoveKeyword(this, CardKeyword.Exhaust);
    }
}
