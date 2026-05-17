using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Akuila123.Akuila123Code.CardPools;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.ValueProps;
using PersonalMod.Debu999PersonalModCode.Extensions;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Akuila123.Akuila123Code.Cards;

/// <summary>
/// 天晶深渊 — 2费攻击牌，稀有。
/// 消耗所有能力牌（手牌/抽牌堆/弃牌堆），每消耗一张造成11点伤害。
/// 升级：每张造成16点伤害。
/// </summary>
[RegisterCard(typeof(AkuilaCardPool))]
public class AbyssOfCrystal : ModCardTemplate
{
    public AbyssOfCrystal()
        : base(2, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy)
    {
    }

    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"res://Akuila123/images/card_portraits/{GetType().Name}.png"
    );

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(11m, ValueProp.Move),
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, nameof(cardPlay.Target));

        // 1. 收集所有牌堆中的能力牌（手牌/抽牌堆/弃牌堆）
        var player = Owner;
        var powerCards = new List<CardModel>();

        foreach (var pileType in new[] { PileType.Hand, PileType.Draw, PileType.Discard })
        {
            var pile = pileType.GetPile(player);
            if (pile?.Cards == null)
                continue;
            powerCards.AddRange(pile.Cards.Where(c => c.Type == CardType.Power || c is ICrystallizeCard { IsCrystallizeMode: true }));
        }

        if (powerCards.Count == 0)
            return;

        // 2. 逐张消耗并计数
        var exhaustCount = 0;
        foreach (var card in powerCards)
        {
            await CardCmd.Exhaust(choiceContext, card);
            exhaustCount++;
        }

        // 3. 造成伤害（每消耗一张 * 单张伤害值）
        var perCardDamage = DynamicVars.Damage.BaseValue;

        for (int i = 0; i < exhaustCount; i++)
        {
            _ = await DamageCmd.Attack(perCardDamage)
                .FromCard(this)
                .Targeting(cardPlay.Target)
                .WithHitFx("vfx/vfx_attack_blunt", tmpSfx: "blunt_attack.mp3")
                .Execute(choiceContext);
        }
        
        

       
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(5); // 11 → 16
    }
}
