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
/// 雷鸣萨迦 — 1费技能牌。
/// 本回合触发吟唱时，每触发一次对所有敌人造成9点伤害。
/// </summary>
[RegisterCard(typeof(AkuilaCardPool))]
public class Thunder : ModCardTemplate
{
    public Thunder()
        : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
    }

    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"res://Akuila123/images/card_portraits/{GetType().Name}.png"
    );

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("ThunderDamage", 9m),
    ];
    
    protected override IEnumerable<string> RegisteredKeywordIds => [MyKeywords.Chant];


    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var damage = DynamicVars["ThunderDamage"].BaseValue;

        //todo: 后续要改
        var power = await PowerCmd.Apply<ThunderPower>(
            choiceContext,
            Owner.Creature,
            damage,
            Owner.Creature,
            this
        );
    }

    protected override void OnUpgrade()
    {
        // 伤害 9 → 14
        DynamicVars["ThunderDamage"].UpgradeValueBy(5);
    }
}
