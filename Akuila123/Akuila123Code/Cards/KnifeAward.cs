using System.Threading.Tasks;
using Akuila123.Akuila123Code.CardPools;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Cards;
using PersonalMod.Debu999PersonalModCode.Extensions;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Akuila123.Akuila123Code.Cards;

/// <summary>
/// 天刀授予 — 10费技能牌，稀有。
/// 抽6张牌。每打出一张牌，如果本卡位于手牌中，本场战斗费用-1。
/// 升级：保留。
/// </summary>
[RegisterCard(typeof(AkuilaCardPool))]
public class KnifeAward : ModCardTemplate
{
    private int _cardPlayedCount;

    public KnifeAward()
        : base(10, CardType.Skill, CardRarity.Rare, TargetType.Self)
    {
    }

    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"res://Akuila123/images/card_portraits/{GetType().Name}.png"
    );

    /// <summary>
    /// 每次有牌被打出时触发。若本卡在手牌中则将费用按已出牌数减1。
    /// </summary>
    public override async Task BeforeCardPlayed(CardPlay cardPlay)
    {
        // 避免本卡自身打出时触发（此时它已在 Play 区，不在手牌）
        if (cardPlay.Card == this)
            return;

        if (cardPlay.Card.Owner != Owner)
            return;

        // 检查本卡是否在手牌中
        var handPile = PileType.Hand.GetPile(Owner);
        if (handPile?.Cards == null || !handPile.Cards.Contains(this))
            return;

        _cardPlayedCount++;
        var newCost = 10 - _cardPlayedCount;
        if (newCost < 0) newCost = 0;
        EnergyCost.SetThisCombat(newCost);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        _ = await CardPileCmd.Draw(choiceContext, 6, Owner);
    }

    protected override void OnUpgrade()
    {
        CardCmd.ApplyKeyword(this, CardKeyword.Retain);
    }
}
