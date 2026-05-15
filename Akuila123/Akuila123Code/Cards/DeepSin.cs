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
/// 深罪之槛 — 2费能力牌。
/// 吟唱1：对所有敌人造成17点伤害。
/// 升级后：对所有敌人造成21点伤害。
/// </summary>
[RegisterCard(typeof(AkuilaCardPool))]
public class DeepSin : ModCardTemplate
{
    public DeepSin()
        : base(2, CardType.Power, CardRarity.Common, TargetType.Self)
    {
    }

    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"res://Akuila123/images/card_portraits/{GetType().Name}.png"
    );

    protected override IEnumerable<string> RegisteredKeywordIds => [MyKeywords.Chant];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("ChantCount", 1m),
        new DynamicVar("ChantDamage", 17m),
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var count = (int)DynamicVars["ChantCount"].BaseValue;
        var damage = DynamicVars["ChantDamage"].BaseValue;

        var power = await PowerCmd.Apply<DeepSinPower>(
            choiceContext,
            Owner.Creature,
            count,
            Owner.Creature,
            this
        );
        power.SetDamage(damage);
    }

    protected override void OnUpgrade()
    {
        // 伤害 17 → 21
        DynamicVars["ChantDamage"].UpgradeValueBy(4);
    }
}
