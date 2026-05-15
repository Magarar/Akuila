// AkuilaLongTerm - 长远规划
// 1费技能牌，消耗
// 效果：随机获得一张本场战斗中打出过的能力牌的两张复制
// 升级后：0费

using System.Collections.Generic;
using System.Threading.Tasks;
using Akuila123.Akuila123Code.CardPools;
using Akuila123.Akuila123Code.Characters;
using Akuila123.Akuila123Code.Extensions;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Akuila123.Akuila123Code.Cards;

/// <summary>
/// 长远规划 — 1费技能牌，消耗。
/// 随机获得一张本场战斗中打出过的能力牌的两张复制。
/// 升级后变为0费。
/// </summary>
[RegisterCard(typeof(AkuilaCardPool))]
[RegisterCharacterStarterCard(typeof(AkuilaCharacter), 1)]
public class LongTerm : ModCardTemplate
{
    public LongTerm()
        : base(1, CardType.Skill, CardRarity.Basic, TargetType.Self)
    {
    }

    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"res://Akuila123/images/card_portraits/{GetType().Name}.png"
    );

    /// <summary>
    /// 卡牌消耗关键字，打出后进入消耗堆。
    /// </summary>
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 从已打出的能力牌中随机取一张
        var sourcePower = PowerTracker.GetRandomPower();
        if (sourcePower == null)
            return;

        for(int i = 0; i < 2; i++)
            await CardPileCmd.AddGeneratedCardToCombat(sourcePower.CreateClone(), PileType.Hand, Owner);

    }

    protected override void OnUpgrade()
    {
        // 升级后费用变为0
        EnergyCost.SetCustomBaseCost(0);
    }
}
