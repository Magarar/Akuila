using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Akuila123.Akuila123Code.CardPools;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Random;
using MegaCrit.Sts2.Core.ValueProps;
using PersonalMod.Debu999PersonalModCode.Powers;
using PersonalMod.PersonalModCode.CardKeywords;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Akuila123.Akuila123Code.Cards;

/// <summary>
/// 破浪守护者 — 1费技能牌，获得格挡并随机触发一个已有吟唱
/// </summary>
[RegisterCard(typeof(AkuilaCardPool))]
public class BreakingWaves : ModCardTemplate
{
    public BreakingWaves()
        : base(1, CardType.Skill, CardRarity.Common, TargetType.Self)
    {
    }

    public override bool GainsBlock => true;
    
    protected override IEnumerable<string> RegisteredKeywordIds => [MyKeywords.Chant];

    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"res://Akuila123/images/card_portraits/{GetType().Name}.png"
    );

    protected override HashSet<CardTag> CanonicalTags => [CardTag.Defend];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new BlockVar(8m, ValueProp.Move),
        new DynamicVar("BuffIncrement", 1m),
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 1. 获得格挡
        _ = await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, cardPlay);

        

        // 3. 随机选一个，发动指定次数
        var triggerCount = (int)DynamicVars["BuffIncrement"].BaseValue;
// 2. 收集玩家身上所有 ChantPower 类型的吟唱能力
        var chantPowers = Owner.Creature.Powers
            .OfType<ChantPower>()
            .ToList();
       
        var targetChant = Rng.Chaotic.NextItem(chantPowers);
        
        for (int i = 0; i < triggerCount; i++)
        {
            if (targetChant == null||targetChant.Amount<=0)
            {
                break;
            }
            await targetChant.TriggerChant(choiceContext);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Block.UpgradeValueBy(3);
        DynamicVars["BuffIncrement"].UpgradeValueBy(1);
    }
}
