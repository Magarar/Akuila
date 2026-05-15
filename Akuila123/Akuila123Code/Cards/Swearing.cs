using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Akuila123.Akuila123Code.CardPools;
using Akuila123.Akuila123Code.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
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
/// 相誓无违 — 2费技能牌。
/// 获得13点格挡。结晶0：谢幕曲：获得16点格挡。
/// </summary>
[RegisterCard(typeof(AkuilaCardPool))]
public class Swearing : ModCardTemplate, ICrystallizeCard
{
    // ===== 结晶配置 =====
    public int BaseCost => 2;
    public int CrystallizeCost => 0;
    public bool IsCrystallizeMode { get; set; }

    public override CardType Type => IsCrystallizeMode ? CardType.Power : CardType.Skill;

    protected override IEnumerable<string> RegisteredKeywordIds => [MyKeywords.Crystallize, MyKeywords.CurtainCall];

    public Swearing()
        : base(2, CardType.Skill, CardRarity.Common, TargetType.Self)
    {
    }

    public override bool GainsBlock => !IsCrystallizeMode;

    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"res://Akuila123/images/card_portraits/{GetType().Name}.png"
    );

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new BlockVar(13m, ValueProp.Move),
        new DynamicVar("CurtainBlock", 13m),
        new DynamicVar("CrystallizeCost", 0m),
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (IsCrystallizeMode && !cardPlay.IsAutoPlay)
        {
            // 结晶模式：施加谢幕曲能力
            var block = DynamicVars["CurtainBlock"].BaseValue;

            var power = await PowerCmd.Apply<SwearingPower>(
                choiceContext,
                Owner.Creature,
                1,
                Owner.Creature,
                this
            );
            power.SetBlockAmount(block);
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
        // 格挡 13 → 18
        DynamicVars.Block.UpgradeValueBy(5);
        // 谢幕曲格挡 16 → 20
        DynamicVars["CurtainBlock"].UpgradeValueBy(4);
    }
}
