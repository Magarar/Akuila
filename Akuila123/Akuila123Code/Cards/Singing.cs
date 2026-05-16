using System.Collections.Generic;
using System.Threading.Tasks;
using Akuila123.Akuila123Code.CardPools;
using Akuila123.Akuila123Code.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Cards;
using PersonalMod.Debu999PersonalModCode.Extensions;
using PersonalMod.PersonalModCode.CardKeywords;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Akuila123.Akuila123Code.Cards;

/// <summary>
/// 放恋于歌 — 2费能力牌。
/// 回合开始时额外抽2张牌。激奏1：抽3张牌。
/// </summary>
[RegisterCard(typeof(AkuilaCardPool))]
public class Singing : ModCardTemplate, IAccelerateCard
{
    // ===== 激奏配置 =====
    public int BaseCost => 2;
    public int AccelCost => 1;
    public bool IsAccelerateMode { get; set; }

    public override CardType Type => IsAccelerateMode ? CardType.Skill : CardType.Power;
    public override TargetType TargetType => TargetType.Self;

    protected override IEnumerable<string> RegisteredKeywordIds => [MyKeywords.Accelerate];

    public Singing()
        : base(2, CardType.Power, CardRarity.Uncommon, TargetType.Self)
    {
    }

    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"res://Akuila123/images/card_portraits/{GetType().Name}.png"
    );

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("DrawCount", 2m),
        new DynamicVar("AccelDraw", 3m),
        new DynamicVar("AccelCost", 1m),
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (IsAccelerateMode&&!cardPlay.IsAutoPlay)
        {
            // 激奏模式：立即抽牌
            var drawNow = (int)DynamicVars["AccelDraw"].BaseValue;
            _ = await CardPileCmd.Draw(choiceContext, drawNow, Owner);
            IsAccelerateMode = false;
        }
        else
        {
            // 正常模式：施加每回合抽牌能力
            var drawCount = (int)DynamicVars["DrawCount"].BaseValue;

            var power = await PowerCmd.Apply<SingingPower>(
                choiceContext,
                Owner.Creature,
                drawCount,
                Owner.Creature,
                this
            );
        }
    }

    protected override void OnUpgrade()
    {
        // 每回合抽牌 2 → 3
        DynamicVars["DrawCount"].UpgradeValueBy(1);
        // 激奏抽牌 3 → 4
        DynamicVars["AccelDraw"].UpgradeValueBy(1);
    }
}
