using System.Linq;
using System.Threading.Tasks;
using Akuila123.Akuila123Code.CardPools;
using Akuila123.Akuila123Code.Extensions;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History.Entries;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using PersonalMod.Debu999PersonalModCode.Extensions;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Akuila123.Akuila123Code.Cards;

/// <summary>
/// 死魂灵 — 3费技能牌。
/// 获得16点格挡。本回合每打出一张能力牌，此牌费用-1。
/// 升级：获得21点格挡。
/// 参考原版 Stomp 的费用减少机制实现。
/// </summary>
[RegisterCard(typeof(AkuilaCardPool))]
public class DeadSoul : ModCardTemplate
{
    public DeadSoul()
        : base(3, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
    }

    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"res://Akuila123/images/card_portraits/{GetType().Name}.png"
    );

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new BlockVar(16m, ValueProp.Unpowered),
    ];

    /// <summary>
    /// 卡牌进入战斗（抽牌/生成）时，检查本回合已打出多少张能力牌并减少费用。
    /// </summary>
    public override Task AfterCardEnteredCombat(CardModel card)
    {
        if (card != this)
            return Task.CompletedTask;
        if (IsClone)
            return Task.CompletedTask;

        var powerCount = PowerTracker.PlayedPowerCardsThisTurn.Count();
        ReduceCostBy(powerCount);
        return Task.CompletedTask;
    }

    /// <summary>
    /// 每次出牌前检查，若打出能力牌则费用-1（仅本回合）。
    /// </summary>
    public override Task BeforeCardPlayed(CardPlay cardPlay)
    {
        if (cardPlay.Card.Owner != Owner)
            return Task.CompletedTask;

        if (cardPlay.Card.Type == CardType.Power || cardPlay.Card is ICrystallizeCard { IsCrystallizeMode: true })
        {
            ReduceCostBy(1);
        }
         
        return Task.CompletedTask;
    }

    private void ReduceCostBy(int amount)
    {
        EnergyCost.AddThisTurn(-amount, false);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        _ = await CreatureCmd.GainBlock(
            Owner.Creature,
            DynamicVars.Block.BaseValue,
            ValueProp.Unpowered,
            cardPlay
        );
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Block.UpgradeValueBy(5); // 16 → 21
    }
}
