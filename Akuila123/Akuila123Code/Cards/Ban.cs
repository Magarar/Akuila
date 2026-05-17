using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Akuila123.Akuila123Code.CardPools;
using Akuila123.Akuila123Code.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Powers;
using PersonalMod.Debu999PersonalModCode.Powers;
using PersonalMod.PersonalModCode.CardKeywords;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Akuila123.Akuila123Code.Cards;

/// <summary>
/// 全域律令 — 1费能力牌，稀有。
/// 吟唱2：对所有敌人造成15点伤害，施加2层虚弱、2层易伤，并使虚弱与易伤效率翻倍。
/// 升级：吟唱3。
/// </summary>
[RegisterCard(typeof(AkuilaCardPool))]
public class Ban : ModCardTemplate
{
    public Ban()
        : base(1, CardType.Power, CardRarity.Ancient, TargetType.Self)
    {
    }

    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"res://Akuila123/images/card_portraits/{GetType().Name}.png"
    );

    protected override IEnumerable<string> RegisteredKeywordIds => [MyKeywords.Chant];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("ChantCount", 2m),
        new DynamicVar("ChantDamage", 15m),
        new DynamicVar("DebuffAmount", 2m),
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var count = (int)DynamicVars["ChantCount"].BaseValue;
        var damage = DynamicVars["ChantDamage"].BaseValue;
        var debuffAmount = (int)DynamicVars["DebuffAmount"].BaseValue;

        // 获取所有存活敌人
        var combatState = Owner.Creature.CombatState;

        // 施加吟唱能力
        var power = await PowerCmd.Apply<BanChantPower>(
            choiceContext,
            Owner.Creature,
            count,
            Owner.Creature,
            this
        );
        power.SetDamage(damage);
        power.SetDebuffAmount(debuffAmount);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["ChantCount"].UpgradeValueBy(1); // 2 → 3
    }
}
