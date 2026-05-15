using System.Collections.Generic;
using System.Threading.Tasks;
using Akuila123.Akuila123Code.CardPools;
using Akuila123.Akuila123Code.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.ValueProps;
using PersonalMod.Debu999PersonalModCode.Extensions;
using PersonalMod.Debu999PersonalModCode.Powers;
using PersonalMod.PersonalModCode.CardKeywords;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Akuila123.Akuila123Code.Cards;

/// <summary>
/// 怪异杀手 — 1费攻击牌。
/// 对所有敌人造成9点伤害。结晶0：吟唱2：对所有敌人造成4点伤害。
/// </summary>
[RegisterCard(typeof(AkuilaCardPool))]
public class StrangeKiller : ModCardTemplate, ICrystallizeCard
{
    // ===== 结晶配置 =====
    public int BaseCost => 1;
    public int CrystallizeCost => 0;
    public bool IsCrystallizeMode { get; set; }

    public override CardType Type => IsCrystallizeMode ? CardType.Power : CardType.Attack;
    public override TargetType TargetType => IsCrystallizeMode? TargetType.Self : TargetType.AllEnemies;

    protected override IEnumerable<string> RegisteredKeywordIds => [MyKeywords.Crystallize, MyKeywords.Chant];

    public StrangeKiller()
        : base(1, CardType.Attack, CardRarity.Common, TargetType.AllEnemies)
    {
    }

    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"res://Akuila123/images/card_portraits/{GetType().Name}.png"
    );

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(9m, ValueProp.Move),
        new DynamicVar("ChantCount", 2m),
        new DynamicVar("ChantDamage", 4m),
        new DynamicVar("CrystallizeCost", 0m),
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (IsCrystallizeMode && !cardPlay.IsAutoPlay)
        {
            // 结晶模式：施加吟唱能力
            var count = (int)DynamicVars["ChantCount"].BaseValue;
            var damage = DynamicVars["ChantDamage"].BaseValue;

            var power = await PowerCmd.Apply<StrangeKillerChantPower>(
                choiceContext,
                Owner.Creature,
                count,
                Owner.Creature,
                this
            );
            power.SetDamage(damage);
            IsCrystallizeMode = false;
        }
        else
        {
            // 正常模式：对全体敌人造成伤害
            var combatState = Owner.Creature.CombatState;
            if (combatState == null)
                return;

            var aliveEnemies = combatState.Enemies?
                .Where(e => e.IsAlive)
                .ToList();

            if (aliveEnemies == null || aliveEnemies.Count == 0)
                return;

            _ = await CreatureCmd.Damage(
                choiceContext,
                aliveEnemies,
                DynamicVars.Damage.BaseValue,
                ValueProp.Unpowered,
                Owner.Creature
            );
        }
    }

    protected override void OnUpgrade()
    {
        // 伤害 9 → 13
        DynamicVars.Damage.UpgradeValueBy(4);
        // 吟唱伤害 4 → 6
        DynamicVars["ChantDamage"].UpgradeValueBy(2);
    }
}
