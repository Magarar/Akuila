using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using PersonalMod.Debu999PersonalModCode.Powers;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Akuila123.Akuila123Code.Powers;

/// <summary>
/// 天刀 — 吟唱能力。触发时对所有敌人造成不可格挡伤害，随后重新获得自身。
/// </summary>
[RegisterPower]
public class AbyssOfKnifePower : ChantPower
{


    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override PowerInstanceType InstanceType => PowerInstanceType.Instanced;

    public override PowerAssetProfile AssetProfile => new(
        IconPath: $"res://Akuila123/images/powers/{GetType().Name}.png",
        BigIconPath: $"res://Akuila123/images/powers/big/{GetType().Name}.png"
    );

    public void SetDamage(decimal damage) => DynamicVars["ChantDamage"].BaseValue = damage;
    public void SetChantCount(decimal count) => DynamicVars["ChantCount"].BaseValue = count;
    
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("ChantCount", 3m),
        new DynamicVar("ChantDamage", 3m),
    ];

    /// <summary>
    /// 吟唱归零时：造成伤害 → 重新获得一次自身。
    /// </summary>
    public override async Task OnChantTrigger(PlayerChoiceContext choiceContext)
    {
        if (Owner == null)
            return;

        var combatState = Owner.CombatState;
        if (combatState == null)
            return;

        var aliveEnemies = combatState.Enemies?
            .Where(e => e.IsAlive)
            .ToList();

        if (aliveEnemies == null || aliveEnemies.Count == 0)
            return;

        // 1. 对所有敌人造成不可格挡伤害
        _ = await CreatureCmd.Damage(
            choiceContext,
            aliveEnemies,
            DynamicVars["ChantDamage"].BaseValue,
            ValueProp.Unpowered,
            Owner
        );

        // 2. 重新获得一次自身（吟唱计数重新开始）
        var newPower = await PowerCmd.Apply<AbyssOfKnifePower>(
            choiceContext,
            Owner,
            DynamicVars["ChantCount"].BaseValue,
            Owner,
            null,
            false
        );
        newPower.SetDamage(DynamicVars["ChantDamage"].BaseValue);
        newPower.SetChantCount(DynamicVars["ChantCount"].BaseValue);
    }
}
