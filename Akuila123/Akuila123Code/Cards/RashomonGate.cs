using System.Collections.Generic;
using System.Threading.Tasks;
using Akuila123.Akuila123Code.CardPools;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Powers;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Akuila123.Akuila123Code.Cards;

/// <summary>
/// 罗生门 — 1费能力牌。
/// 获得1点力量，1点敏捷。
/// 升级后：获得2点力量，2点敏捷。
/// </summary>
[RegisterCard(typeof(AkuilaCardPool))]
public class RashomonGate : ModCardTemplate
{
    public RashomonGate()
        : base(1, CardType.Power, CardRarity.Common, TargetType.Self)
    {
    }

    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"res://Akuila123/images/card_portraits/{GetType().Name}.png"
    );

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("Strength", 1m),
        new DynamicVar("Dexterity", 1m),
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var strAmount = (int)DynamicVars["Strength"].BaseValue;
        var dexAmount = (int)DynamicVars["Dexterity"].BaseValue;

        _ = await PowerCmd.Apply<StrengthPower>(
            choiceContext, Owner.Creature, strAmount, Owner.Creature, this
        );

        _ = await PowerCmd.Apply<DexterityPower>(
            choiceContext, Owner.Creature, dexAmount, Owner.Creature, this
        );
    }

    protected override void OnUpgrade()
    {
        DynamicVars["Strength"].UpgradeValueBy(1);
        DynamicVars["Dexterity"].UpgradeValueBy(1);
    }
}
