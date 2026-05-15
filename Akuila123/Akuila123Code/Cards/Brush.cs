using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Akuila123.Akuila123Code.CardPools;
using Akuila123.Akuila123Code.Extensions;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Cards;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Akuila123.Akuila123Code.Cards;

/// <summary>
/// 执拗情绪笔刷 — 2费技能牌。
/// 消耗。打出本回合打出过的能力牌。
/// 升级：保留。
/// </summary>
[RegisterCard(typeof(AkuilaCardPool))]
public class Brush : ModCardTemplate
{
    public Brush()
        : base(2, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
    }

    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"res://Akuila123/images/card_portraits/{GetType().Name}.png"
    );

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var powerCards = PowerTracker.PlayedPowerCards;
        if (powerCards.Count == 0)
            return;

        // 参照 CardPileCmd.AutoPlayFromDrawPile 模式：
        // 先全部加入 Play 区，再逐个 AutoPlay
        var clones = powerCards.Select(c => c.CreateClone()).ToList();

        foreach (var clone in clones)
            await CardPileCmd.Add(clone, PileType.Play);

        foreach (var clone in clones)
        {
            await CardCmd.AutoPlay(choiceContext, clone, null);
        }
    }

    protected override void OnUpgrade()
    {
        CardCmd.ApplyKeyword(this, CardKeyword.Retain);
    }
}
