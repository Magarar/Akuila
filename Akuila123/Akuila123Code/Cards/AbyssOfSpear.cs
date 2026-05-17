using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Akuila123.Akuila123Code.CardPools;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.ValueProps;
using PersonalMod.Debu999PersonalModCode.Extensions;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Akuila123.Akuila123Code.Cards;

/// <summary>
/// 天枪深渊 — 2费攻击牌，稀有。
/// 移除你所有能力，每移除一个，对所有敌人造成14点伤害。
/// 升级：每移除一个造成19点伤害。
/// </summary>
[RegisterCard(typeof(AkuilaCardPool))]
public class AbyssOfSpear : ModCardTemplate
{
    public AbyssOfSpear()
        : base(2, CardType.Attack, CardRarity.Rare, TargetType.None)
    {
    }

    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"res://Akuila123/images/card_portraits/{GetType().Name}.png"
    );

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(14,ValueProp.Move),
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 1. 获取所有能力（Buff + Debuff）
        var powers = Owner.Creature.Powers.Where(p => p.Type == PowerType.Buff).ToList();
        if (powers.Count == 0)
            return;

        // 2. 逐项移除并计数
        var removedCount = 0;
        foreach (var power in powers)
        {
            if (power is ModPowerTemplate modPower)
            {
                await PowerCmd.Remove(modPower);
                removedCount++;
            }
            else
            {
                power.SetAmount(0);
                removedCount++;
            }
        }

        if (removedCount <= 0)
            return;

        // 3. 计算总伤害 = 移除数 × 单次伤害
        var perPowerDamage = (int)DynamicVars.Damage.BaseValue;

        // 4. 对所有敌人造成伤害
        var combatState = Owner.Creature.CombatState;
        if (combatState == null)
            return;

        var aliveEnemies = combatState.Enemies?
            .Where(e => e.IsAlive)
            .ToList();

        if (aliveEnemies == null || aliveEnemies.Count == 0)
            return;

        for (int i = 0; i < removedCount; i++)
        {
            _ = await CreatureCmd.Damage(
                choiceContext,
                aliveEnemies,
                perPowerDamage,
                ValueProp.Unpowered,
                Owner.Creature,
                this
            );
        }

        
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(5); // 14 → 19
    }
}
