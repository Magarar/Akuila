using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Akuila123.Akuila123Code.CardPools;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Cards;
using PersonalMod.Debu999PersonalModCode.Powers;
using PersonalMod.PersonalModCode.CardKeywords;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Akuila123.Akuila123Code.Cards;

/// <summary>
/// 天眼授予 — 1费技能牌，稀有。
/// 所有吟唱计数+2。发动所有吟唱能力一次。消耗。
/// 升级：移除消耗。
/// </summary>
[RegisterCard(typeof(AkuilaCardPool))]
public class EyesAward : ModCardTemplate
{
    public EyesAward()
        : base(1, CardType.Skill, CardRarity.Rare, TargetType.Self)
    {
    }

    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"res://Akuila123/images/card_portraits/{GetType().Name}.png"
    );

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override IEnumerable<string> RegisteredKeywordIds => [MyKeywords.Chant];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("BuffIncrement", 2m),
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 1. 获取玩家身上所有 ChantPower
        var chantPowers = Owner.Creature.Powers
            .OfType<ChantPower>()
            .ToList();

        // 2. 所有吟唱计数 +BuffIncrement
        var increment = (int)DynamicVars["BuffIncrement"].BaseValue;

        foreach (var chant in chantPowers)
        {
            chant.SetAmount(chant.Amount + increment);
        }

        // 3. 触发所有吟唱能力一次
        foreach (var chant in chantPowers)
        {
            await chant.TriggerChant(choiceContext);
        }
    }

    protected override void OnUpgrade()
    {
        // 移除消耗
        CardCmd.RemoveKeyword(this, CardKeyword.Exhaust);
    }
}
