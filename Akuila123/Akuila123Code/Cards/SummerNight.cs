using System.Collections.Generic;
using System.Threading.Tasks;
using Akuila123.Akuila123Code.CardPools;
using Akuila123.Akuila123Code.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.ValueProps;
using PersonalMod.Debu999PersonalModCode.Extensions;
using PersonalMod.Debu999PersonalModCode.Powers;
using PersonalMod.PersonalModCode.CardKeywords;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Akuila123.Akuila123Code.Cards;

/// <summary>
/// 真夏夜夜 — 2费技能牌。
/// 获得12点格挡。结晶1：吟唱3：谢幕曲：将一张无结晶的真夏夜夜加入手牌。
/// </summary>
[RegisterCard(typeof(AkuilaCardPool))]
public class SummerNight : ModCardTemplate, ICrystallizeCard
{
    // ===== 结晶配置 =====
    public int BaseCost => 2;
    public int CrystallizeCost => 1;
    public bool IsCrystallizeMode { get; set; }

    public override CardType Type => IsCrystallizeMode ? CardType.Power : CardType.Skill;
    public override TargetType TargetType => TargetType.Self;

    protected override IEnumerable<string> RegisteredKeywordIds => [MyKeywords.Crystallize, MyKeywords.Chant, MyKeywords.CurtainCall];

    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [HoverTipFactory.FromCard<SummerNightToken>()];

    public SummerNight()
        : base(2, CardType.Skill, CardRarity.Common, TargetType.Self)
    {
    }

    public override bool GainsBlock => !IsCrystallizeMode;

    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"res://Akuila123/images/card_portraits/{GetType().Name}.png"
    );

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new BlockVar(12m, ValueProp.Move),
        new DynamicVar("ChantCount", 3m),
        new DynamicVar("CrystallizeCost", 1m),
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (IsCrystallizeMode && !cardPlay.IsAutoPlay)
        {
            // 结晶模式：施加吟唱+谢幕曲能力
            var count = (int)DynamicVars["ChantCount"].BaseValue;
            var upgraded = CurrentUpgradeLevel > 0;

            var power = await PowerCmd.Apply<SummerNightChantPower>(
                choiceContext,
                Owner.Creature,
                count,
                Owner.Creature,
                this
            );
            power.SetUpgraded(upgraded);
            IsCrystallizeMode = false;
        }
        else
        {
            // 正常模式：获得格挡
            _ = await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, cardPlay);
        }
    }

    protected override void OnUpgrade()
    {
        // 格挡 12 → 15
        DynamicVars.Block.UpgradeValueBy(3);
    }
}
