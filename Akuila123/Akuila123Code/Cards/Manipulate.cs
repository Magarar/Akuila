using System.Collections.Generic;
using System.Threading.Tasks;
using Akuila123.Akuila123Code.CardPools;
using Akuila123.Akuila123Code.Powers;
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
/// 操量 — 2费能力牌。
/// 吟唱5：使牌组中所有攻击牌造成的伤害+3，技能牌获得的格挡+3。
/// 升级：固有。
/// </summary>
[RegisterCard(typeof(AkuilaCardPool))]
public class Manipulate : ModCardTemplate
{
    public Manipulate()
        : base(2, CardType.Power, CardRarity.Uncommon, TargetType.Self)
    {
    }

    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"res://Akuila123/images/card_portraits/{GetType().Name}.png"
    );

    protected override IEnumerable<string> RegisteredKeywordIds => [MyKeywords.Chant];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("ChantCount", 5m),
        new DynamicVar("BuffAmount", 3m),
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var count = (int)DynamicVars["ChantCount"].BaseValue;
        var buffAmount = DynamicVars["BuffAmount"].BaseValue;

        var power = await PowerCmd.Apply<ManipulatePower>(
            choiceContext,
            Owner.Creature,
            count,
            Owner.Creature,
            this
        );
        power.SetBuffAmount(buffAmount);
    }

    protected override void OnUpgrade()
    {
        CardCmd.ApplyKeyword(this, CardKeyword.Innate);
    }
}
