using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Akuila123.Akuila123Code.CardPools;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.Cards;
using PersonalMod.Debu999PersonalModCode.Extensions;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Akuila123.Akuila123Code.Cards;

/// <summary>
/// 摸了 — 2费技能牌。
/// 将所有手牌中的能力牌转变为压燃料。
/// 升级：转变为燃料+。
/// </summary>
[RegisterCard(typeof(AkuilaCardPool))]
public class Rest : ModCardTemplate
{
    public Rest()
        : base(2, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
    }

    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"res://Akuila123/images/card_portraits/{GetType().Name}.png"
    );

    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [HoverTipFactory.FromCard<Fuel>()];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var source = this;

        // 获取所有手牌/抽牌堆/弃牌堆中的能力牌
        var pileTypes = new[] { PileType.Hand, PileType.Draw, PileType.Discard };
        var powerCards = pileTypes
            .Select(p => p.GetPile(Owner))
            .Where(pile => pile != null)
            .SelectMany(pile => pile.Cards)
            .Where(c => c.Type == CardType.Power || c is ICrystallizeCard {IsCrystallizeMode: true})
            .ToList();

        foreach (var ecard in powerCards)
        {
            var fuel = source.CombatState.CreateCard<Fuel>(source.Owner);
            if (source.IsUpgraded)
                CardCmd.Upgrade(fuel);

            await CardCmd.Transform(ecard, fuel);
        }
    }

    protected override void OnUpgrade()
    {
        // 升级：生成的燃料自动为 Fuel+（由 OnPlay 中 IsUpgraded 控制）
    }
}
