using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using PersonalMod.Debu999PersonalModCode.Powers;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Akuila123.Akuila123Code.Powers;

/// <summary>
/// 全域律令 — 吟唱能力。
/// 触发时：对所有敌人造成伤害，施加虚弱与易伤。
/// </summary>
[RegisterPower]
public class BanChantPower : ChantPower
{

    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override PowerInstanceType InstanceType => PowerInstanceType.Instanced;

    public override PowerAssetProfile AssetProfile => new(
        IconPath: $"res://Akuila123/images/powers/{GetType().Name}.png",
        BigIconPath: $"res://Akuila123/images/powers/big/{GetType().Name}.png"
    );
    
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(15,ValueProp.Unpowered),
        new DynamicVar("DebuffAmount", 2m)
    ];

    public void SetDamage(decimal damage)
    {
        AssertMutable();
        DynamicVars.Damage.BaseValue = damage;
    }

    public void SetDebuffAmount(int amount)
    {
        AssertMutable();
        DynamicVars["DebuffAmount"].BaseValue = amount;
    }

    public override async Task OnChantTrigger(PlayerChoiceContext choiceContext)
    {
        if (Owner == null)
            return;
        
        var _damage = DynamicVars.Damage.BaseValue;
        var _debuffAmount = (int)DynamicVars["DebuffAmount"].BaseValue;

        var combatState = Owner.CombatState;
        if (combatState == null)
            return;

        var aliveEnemies = combatState.Enemies?
            .Where(e => e.IsAlive)
            .ToList();

        if (aliveEnemies == null || aliveEnemies.Count == 0)
            return;

        // 1. 对所有敌人造成伤害
        _ = await CreatureCmd.Damage(
            choiceContext,
            aliveEnemies,
            _damage,
            ValueProp.Unpowered,
            Owner
        );

        // 2. 对所有敌人施加虚弱
        _ = await PowerCmd.Apply<WeakPower>(
            choiceContext,
            aliveEnemies,
            _debuffAmount,
            Owner,
            null,
            false
        );

        // 3. 对所有敌人施加易伤
        _ = await PowerCmd.Apply<VulnerablePower>(
            choiceContext,
            aliveEnemies,
            _debuffAmount,
            Owner,
            null,
            false
        );
        
        await PowerCmd.Apply<DebilitatePower>(
            choiceContext,
            aliveEnemies,
            _debuffAmount,
            Owner,
            null,
            false
        );
    }
}
