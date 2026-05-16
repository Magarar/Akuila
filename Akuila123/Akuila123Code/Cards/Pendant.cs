using System.Linq;
using System.Threading.Tasks;
using Akuila123.Akuila123Code.CardPools;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Cards;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Akuila123.Akuila123Code.Cards;

/// <summary>
/// 宝石吊坠 — 1费技能牌。
/// 打出弃牌堆最后一张牌，使其消耗。
/// </summary>
[RegisterCard(typeof(AkuilaCardPool))]
public class Pendant : ModCardTemplate
{
    public Pendant()
        : base(1, CardType.Skill, CardRarity.Common, TargetType.Self)
    {
    }

    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"res://Akuila123/images/card_portraits/{GetType().Name}.png"
    );

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 1. 取弃牌堆最后一张牌
        var discardPile = Owner.PlayerCombatState?.DiscardPile;
        var targetCard = discardPile?.Cards?.LastOrDefault();

        if (targetCard == null)
            return;

        // 2. 设为打出后消耗
        targetCard.ExhaustOnNextPlay = true;
        await CardPileCmd.Add(targetCard, PileType.Play);

        // 3. 自动打出
        await CardCmd.AutoPlay(choiceContext, targetCard, null);
    }

    protected override void OnUpgrade()
    {
        // 升级：0费
        EnergyCost.SetCustomBaseCost(0);
    }
}
