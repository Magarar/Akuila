// IllusoryMirror - 幻妄苍镜
// 1费能力牌，目标自身
// 效果：获得吟唱2（每回合对随机一名敌人造成10点伤害，触发2次后消失）
// 升级：吟唱2 → 吟唱3

using System.Collections.Generic;
using System.Threading.Tasks;
using Akuila123.Akuila123Code.CardPools;
using Akuila123.Akuila123Code.Characters;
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
/// 阿库莉亚的吟唱 — 1费能力牌。
/// 吟唱2：每回合对随机一名敌人造成10点伤害，触发2次后消失。
/// 升级后：吟唱3（触发3次后消失）。
/// </summary>
[RegisterCard(typeof(AkuilaCardPool))]
[RegisterCharacterStarterCard(typeof(AkuilaCharacter), 1)]
public class IllusoryMirror : ModCardTemplate
{
    public IllusoryMirror()
        : base(1, CardType.Power, CardRarity.Basic, TargetType.Self)
    {
    }

    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"res://Akuila123/images/card_portraits/{GetType().Name}.png"
    );

    protected override IEnumerable<string> RegisteredKeywordIds => [MyKeywords.Chant];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("ChantCount", 2m),
        new DynamicVar("ChantDamage", 10m),
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var count = (int)DynamicVars["ChantCount"].BaseValue;
        var damage = DynamicVars["ChantDamage"].BaseValue;

        var power = await PowerCmd.Apply<IllusoryMirrorPower>(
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
        // 吟唱2 → 吟唱3
        DynamicVars["ChantCount"].UpgradeValueBy(1);
    }
}
