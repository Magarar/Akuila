using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Akuila123.Akuila123Code.CardPools;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Random;
using PersonalMod.Debu999PersonalModCode.Extensions;
using PersonalMod.PersonalModCode.CardKeywords;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Akuila123.Akuila123Code.Cards;

/// <summary>
/// 天书授予 — 2费技能牌。
/// 随机从抽牌堆中选择一张能力牌，从弃牌堆中选择一张技能牌，
/// 从消耗堆中选择一张攻击牌加入手牌。激奏0：抽一张牌。
/// 升级：1费。
/// </summary>
[RegisterCard(typeof(AkuilaCardPool))]
public class HeavenlyBookAward : ModCardTemplate, IAccelerateCard
{
    // ===== 激奏配置 =====
    public int BaseCost => 2;
    public int AccelCost => 0;
    public bool IsAccelerateMode { get; set; }

    public override CardType Type => CardType.Skill;
    public override TargetType TargetType => TargetType.Self;

    protected override IEnumerable<string> RegisteredKeywordIds => [MyKeywords.Accelerate];

    public HeavenlyBookAward()
        : base(2, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
    }

    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"res://Akuila123/images/card_portraits/{GetType().Name}.png"
    );

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("AccelCost", 0m),
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (IsAccelerateMode&&!cardPlay.IsAutoPlay)
        {
            // 激奏模式：抽一张牌
            _ = await CardPileCmd.Draw(choiceContext, 1, Owner);
            IsAccelerateMode = false;
            return;
        }

        // 1. 从抽牌堆中随机选一张能力牌加入手牌
        var drawPile = PileType.Draw.GetPile(Owner);
        var powerCards = drawPile?.Cards.Where(c => c.Type == CardType.Power).ToList() ?? [];
        if (powerCards.Count > 0)
        {
            var pick = Rng.Chaotic.NextItem(powerCards);
            await CardPileCmd.Add(pick, PileType.Hand);
        }

        // 2. 从弃牌堆中随机选一张技能牌加入手牌
        var discardPile = PileType.Discard.GetPile(Owner);
        var skillCards = discardPile?.Cards.Where(c => c.Type == CardType.Skill).ToList() ?? [];
        if (skillCards.Count > 0)
        {
            var pick = Rng.Chaotic.NextItem(skillCards);
            await CardPileCmd.Add(pick, PileType.Hand);
        }

        // 3. 从消耗堆中随机选一张攻击牌加入手牌
        var exhaustPile = PileType.Exhaust.GetPile(Owner);
        var attackCards = exhaustPile?.Cards.Where(c => c.Type == CardType.Attack).ToList() ?? [];
        if (attackCards.Count > 0)
        {
            var pick = Rng.Chaotic.NextItem(attackCards);
            await CardPileCmd.Add(pick, PileType.Hand);
        }
    }

    protected override void OnUpgrade()
    {
        EnergyCost.SetCustomBaseCost(1); // 2 → 1
    }
}
