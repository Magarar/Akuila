using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Akuila123.Akuila123Code.CardPools;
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
/// 星符敕令 — 0费技能牌，消耗。使自己的所有吟唱计数+2（升级+4）。
/// </summary>
[RegisterCard(typeof(AkuilaCardPool))]
public class StarEdict : ModCardTemplate
{
    public StarEdict()
        : base(1, CardType.Skill, CardRarity.Common, TargetType.Self)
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
        // 获取玩家身上所有 ChantPower，每个计数 +ChantIncrement
        var chantPowers = Owner.Creature.Powers
            .OfType<ChantPower>()
            .ToList();

        var increment = (int)DynamicVars["BuffIncrement"].BaseValue;

        foreach (var chant in chantPowers)
        {
            chant.SetAmount(chant.Amount + increment);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars["BuffIncrement"].UpgradeValueBy(2);
    }
}
