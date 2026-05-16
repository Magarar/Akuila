using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Akuila123.Akuila123Code.CardPools;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.Cards;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Akuila123.Akuila123Code.Cards;

/// <summary>
/// 槲寄生的岛之绊 — 1费技能牌。
/// 消耗所有手牌，每消耗一张牌，将一张罗生门加入手牌。消耗。
/// 升级：放入的罗生门为升级版。
/// </summary>
[RegisterCard(typeof(AkuilaCardPool))]
public class Mistletoe : ModCardTemplate
{
    public Mistletoe()
        : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
    }

    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"res://Akuila123/images/card_portraits/{GetType().Name}.png"
    );
    
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [HoverTipFactory.FromCard<RashomonGate>()];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var player = Owner;
        var combatState = this.CombatState;

        if (combatState == null)
            return;

        // 获取所有手牌（Mistletoe 本身已在 Play 区，不在手牌中）
        var handPile = PileType.Hand.GetPile(player);
        var handCards = handPile?.Cards.ToList() ?? [];

        var upgraded = IsUpgraded;

        // 消耗每张手牌，每张生成一张罗生门加入手牌
        foreach (var card in handCards)
        {
            await CardCmd.Exhaust(choiceContext, card);

            var gate = combatState.CreateCard<RashomonGate>(player);
            if (upgraded)
            {
                gate.UpgradeInternal();
                gate.FinalizeUpgradeInternal();
            }
            await CardPileCmd.AddGeneratedCardToCombat(gate, PileType.Hand, player);
        }
    }

    protected override void OnUpgrade()
    {
        // 升级：生成的罗生门自动为升级版（由 OnPlay 中 upgraded 标志控制）
    }
}
