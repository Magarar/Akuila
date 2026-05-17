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
/// 天刀深渊 — 2费能力牌，稀有。
/// 吟唱3：对所有敌人造成3点不可格挡伤害。
/// 发动能力时，再次获得一次该能力。
/// 升级：改为吟唱5，伤害5点。
/// </summary>
[RegisterCard(typeof(AkuilaCardPool))]
public class AbyssOfKnife : ModCardTemplate
{
    public AbyssOfKnife()
        : base(2, CardType.Power, CardRarity.Rare, TargetType.Self)
    {
    }

    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"res://Akuila123/images/card_portraits/{GetType().Name}.png"
    );

    protected override IEnumerable<string> RegisteredKeywordIds => [MyKeywords.Chant];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("ChantCount", 3m),
        new DynamicVar("ChantDamage", 3m),
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var chantCount = (int)DynamicVars["ChantCount"].BaseValue;
        var damage = DynamicVars["ChantDamage"].BaseValue;

        // 施加一次吟唱能力（触发时会重新获得自身，形成自循环）
        var power = await PowerCmd.Apply<AbyssOfKnifePower>(
            choiceContext,
            Owner.Creature,
            chantCount,
            Owner.Creature,
            this
        );
        power.SetDamage(damage);
        power.SetChantCount(chantCount);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["ChantCount"].UpgradeValueBy(2);  // 3 → 5
        DynamicVars["ChantDamage"].UpgradeValueBy(2); // 3 → 5
    }
}
