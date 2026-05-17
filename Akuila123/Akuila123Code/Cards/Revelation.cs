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
/// 龙之启示 — 1费能力牌，稀有。
/// 吟唱3。谢幕曲：永久获得1点最大能量。
/// 升级：永久获得2点最大能量。
/// </summary>
[RegisterCard(typeof(AkuilaCardPool))]
public class Revelation : ModCardTemplate
{
    public Revelation()
        : base(1, CardType.Power, CardRarity.Rare, TargetType.Self)
    {
    }

    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"res://Akuila123/images/card_portraits/{GetType().Name}.png"
    );

    protected override IEnumerable<string> RegisteredKeywordIds => [MyKeywords.Chant];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("ChantCount", 3m),
        new EnergyVar(1)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var chantCount = (int)DynamicVars["ChantCount"].BaseValue;
        var energyAmount = (int)DynamicVars.Energy.BaseValue;

        // 施加吟唱能力（谢幕曲触发时获得永久能量）
        var power = await PowerCmd.Apply<RevelationPower>(
            choiceContext,
            Owner.Creature,
            chantCount,
            Owner.Creature,
            this
        );
        power.SetEnergyAmount(energyAmount);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Energy.UpgradeValueBy(1); // 1 → 2
    }
}
