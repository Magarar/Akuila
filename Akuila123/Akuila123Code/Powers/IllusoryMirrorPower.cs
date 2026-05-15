// IllusoryMirrorPower - 阿库莉亚的吟唱能力
// 每回合开始时计数器-1，对随机一名敌人造成伤害，归零时移除自身。
// 使用方式：PowerCmd.Apply<IllusoryMirrorPower>(context, creature, amount, creature, card)

using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Random;
using MegaCrit.Sts2.Core.ValueProps;
using PersonalMod.Debu999PersonalModCode.Powers;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Akuila123.Akuila123Code.Powers;

/// <summary>
/// 阿库莉亚的吟唱能力。
/// Amount 为剩余触发次数，每回合开始时-1，触发对随机一名敌人造成伤害，归零时移除。
/// </summary>
[RegisterPower]
public class IllusoryMirrorPower : ChantPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    /// <summary>
    /// 每张吟唱独立计数，互不干扰。
    /// </summary>
    public override PowerInstanceType InstanceType => PowerInstanceType.Instanced;

    public override PowerAssetProfile AssetProfile => new(
        IconPath: $"res://Akuila123/images/powers/{GetType().Name}.png",
        BigIconPath: $"res://Akuila123/images/powers/big/{GetType().Name}.png"
    );

    /// <summary>
    /// 设置伤害值（卡牌打出后调用）。
    /// </summary>
    public void SetDamage(decimal damage)
    {
        AssertMutable();
        DynamicVars.Damage.BaseValue = damage;
    }

    protected override IEnumerable<DynamicVar> CanonicalVars
        => [new DamageVar(10m, ValueProp.Unpowered)];

    public override async Task OnChantTrigger(PlayerChoiceContext choiceContext)
    {
        if (Owner == null)
            return ;

        var combatState = Owner.CombatState;
        if (combatState == null)
            return;

        var aliveEnemies = combatState.Enemies?
            .Where(e => e.IsAlive)
            .ToList();

        if (aliveEnemies == null || aliveEnemies.Count == 0)
            return;

        // 随机选择一名存活敌人
        var target = Rng.Chaotic.NextItem(aliveEnemies);

        _ = await CreatureCmd.Damage(
            choiceContext,
            new List<Creature> { target },
            DynamicVars.Damage.BaseValue,
            ValueProp.Unpowered,
            Owner
        );
    }
}
