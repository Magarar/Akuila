using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Akuila123.Akuila123Code.CardPools;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Random;
using PersonalMod.Debu999PersonalModCode.Extensions;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Akuila123.Akuila123Code.Cards;

/// <summary>
/// 灾祸之兽 — 2费技能牌，消耗。
/// 将抽牌堆中随机三张能力牌加入你的手牌，使其本回合可以免费打出。
/// 升级：固有。
/// </summary>
[RegisterCard(typeof(AkuilaCardPool))]
public class Calamity : ModCardTemplate
{
    public Calamity()
        : base(2, CardType.Skill, CardRarity.Rare, TargetType.Self)
    {
    }

    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"res://Akuila123/images/card_portraits/{GetType().Name}.png"
    );

    /// <summary>
    /// 打出后消耗。
    /// </summary>
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 获取抽牌堆
        var drawPile = PileType.Draw.GetPile(Owner);
        if (drawPile == null)
            return;

        // 筛选能力牌
        var powerCards = drawPile.Cards
            .Where(c => c.Type == CardType.Power)
            .ToList();

        if (powerCards.Count == 0)
            return;

        // 随机洗牌后取前 3 张（若不足 3 张则全取）
        Rng.Chaotic.Shuffle(powerCards);
        var picks = powerCards.Take(3);

        foreach (var pick in picks)
        {
            pick.SetToFreeThisCombat();
            await CardPileCmd.Add(pick, PileType.Hand);
        }
    }

    protected override void OnUpgrade()
    {
        CardCmd.ApplyKeyword(this, CardKeyword.Innate);
    }
}
