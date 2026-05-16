using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Akuila123.Akuila123Code.CardPools;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.ValueProps;
using PersonalMod.Debu999PersonalModCode.Extensions;
using STS2RitsuLib;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Akuila123.Akuila123Code.Cards;

/// <summary>
/// 盛夏清忆 — 0费攻击牌。
/// 造成6点伤害。打出能力牌时，将这张牌从弃牌堆返回手牌。
/// 升级：造成8点伤害。
/// </summary>
[RegisterCard(typeof(AkuilaCardPool))]
public class Summer : ModCardTemplate
{
    static Summer()
    {
        RitsuLibFramework.SubscribeLifecycle<CardPlayingEvent>(OnCardPlaying);
    }

    public Summer()
        : base(0, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy)
    {
    }

    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"res://Akuila123/images/card_portraits/{GetType().Name}.png"
    );

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(6m, ValueProp.Move),
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, nameof(cardPlay.Target));

        _ = await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this)
            .Targeting(cardPlay.Target)
            .WithHitFx("vfx/vfx_attack_blunt", tmpSfx: "blunt_attack.mp3")
            .Execute(choiceContext);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(2); // 6 → 8
    }

    private static void OnCardPlaying(CardPlayingEvent evt)
    {
        try
        {
            var cardPlay = evt.CardPlay;
            if (cardPlay?.Card == null)
                return;

            if (cardPlay.Card.Type == CardType.Power || cardPlay.Card is ICrystallizeCard { IsCrystallizeMode: true })
            {
                var player = cardPlay.Card.Owner;
                if (player == null)
                    return;

                var discardPile = PileType.Discard.GetPile(player);
                if (discardPile == null)
                    return;

                var summer = discardPile.Cards.Where(c => c is Summer).ToList();
                if (summer == null || summer.Count == 0)
                    return;

                CardPileCmd.Add(summer, PileType.Hand);
            }
        }
        catch
        {
            // 静默失败
        }
    }
}
