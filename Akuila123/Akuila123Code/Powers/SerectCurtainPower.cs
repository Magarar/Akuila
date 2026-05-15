using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Random;
using MegaCrit.Sts2.Core.ValueProps;
using PersonalMod.Debu999PersonalModCode.Extensions;
using PersonalMod.Debu999PersonalModCode.Powers;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Akuila123.Akuila123Code.Powers;

/// <summary>
/// 瓦雷弗尔的秘密 — 谢幕曲能力。
/// Amount=1，触发一次后移除并对随机敌人造成伤害。
/// </summary>
[RegisterPower]
public class SerectCurtainPower : ModPowerTemplate, IRemovablePower
{
    private bool _triggered;

    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    public override PowerInstanceType InstanceType => PowerInstanceType.Instanced;

    public override PowerAssetProfile AssetProfile => new(
        IconPath: $"res://Akuila123/images/powers/{GetType().Name}.png",
        BigIconPath: $"res://Akuila123/images/powers/big/{GetType().Name}.png"
    );

    protected override IEnumerable<DynamicVar> CanonicalVars
        => [new DamageVar(10m, ValueProp.Unpowered)];
    /// <summary>
    /// 设置固定伤害值（用于升级适配）。
    /// </summary>
    public void SetDamage(decimal damage)
    {
        AssertMutable();
        DynamicVars.Damage.BaseValue = damage;
    }
    
    Task IRemovablePower.OnRemoved() => OnRemoved();

    /// <summary>
    /// 能力被移除时，对随机一名存活敌人造成伤害。
    /// </summary>
    protected async Task OnRemoved()
    {
        if (_triggered)
            return;
        _triggered = true;
        

        var ctx = new ThrowingPlayerChoiceContext();
        if (ctx == null)
            return;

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


        var target = Rng.Chaotic.NextItem(aliveEnemies);

        _ = await CreatureCmd.Damage(
            ctx,
            [target],
            (int)DynamicVars.Damage.BaseValue,
            ValueProp.Unpowered,
            Owner
        );

    }
}
