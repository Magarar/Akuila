using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Akuila123.Akuila123Code.CardPools;
using Akuila123.Akuila123Code.Extensions;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Akuila123.Akuila123Code.Cards;

/// <summary>
/// M理论弦 — 1费攻击牌。
/// 造成6点伤害。本场战斗每打出一张能力牌，伤害增加4。
/// 升级：伤害增加5。
/// </summary>
[RegisterCard(typeof(AkuilaCardPool))]
public class Theoretical : ModCardTemplate
{
    public Theoretical()
        : base(1, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
    }

    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"res://Akuila123/images/card_portraits/{GetType().Name}.png"
    );

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new PowerScaledDamageVar(6m, ValueProp.Move),
        new DynamicVar("PowerBonus", 4m),
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, nameof(cardPlay.Target));

        var baseDamage = DynamicVars.Damage.BaseValue;
        var powerBonus = DynamicVars["PowerBonus"].BaseValue;
        var powerCount = PowerTracker.GetPlayedPowerCount();

        var totalDamage = baseDamage + (powerCount * powerBonus);

        _ = await DamageCmd.Attack(totalDamage)
            .FromCard(this)
            .Targeting(cardPlay.Target)
            .WithHitFx("vfx/vfx_attack_blunt", tmpSfx: "blunt_attack.mp3")
            .Execute(choiceContext);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["PowerBonus"].UpgradeValueBy(1); // 4 → 5
    }
}
