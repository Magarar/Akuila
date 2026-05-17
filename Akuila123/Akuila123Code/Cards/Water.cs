using System;
using System.Linq;
using System.Threading.Tasks;
using Akuila123.Akuila123Code.CardPools;
using Akuila123.Akuila123Code.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Cards;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Akuila123.Akuila123Code.Cards;

/// <summary>
/// 无尽圣泉 — 2费能力牌。
/// 你的能力牌费用-1（本场战斗）。战斗中临时加入的能力牌也享受减费。
/// 升级：固有。
/// </summary>
[RegisterCard(typeof(AkuilaCardPool))]
public class Water : ModCardTemplate
{
    private static readonly PileType[] _allPiles =
        [PileType.Hand, PileType.Draw, PileType.Discard];

    public Water()
        : base(2, CardType.Power, CardRarity.Rare, TargetType.Self)
    {
    }

    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"res://Akuila123/images/card_portraits/{GetType().Name}.png"
    );

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 施加能力标记
        _ = await PowerCmd.Apply<WaterPower>(
            choiceContext,
            Owner.Creature,
            1,
            Owner.Creature,
            this
        );

        // 立即发动：令牌堆中所有能力牌费用永久-1（本场战斗）
        foreach (var pileType in _allPiles)
        {
            var pile = pileType.GetPile(Owner);
            if (pile == null) continue;

            foreach (var card in pile.Cards)
            {
                if (card.Type == CardType.Power)
                {
                    card.EnergyCost.AddThisCombat(-1);
                }
            }
        }
    }

    protected override void OnUpgrade()
    {
        CardCmd.ApplyKeyword(this, CardKeyword.Innate);
    }
}
