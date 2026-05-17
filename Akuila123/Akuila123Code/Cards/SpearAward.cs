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
/// 天枪授予 — 2费攻击牌，稀有。
/// 对所有敌人造成21点伤害。移除你右数第一个能力。
/// 升级：造成28点伤害。
/// </summary>
[RegisterCard(typeof(AkuilaCardPool))]
public class SpearAward : ModCardTemplate
{
    public SpearAward()
        : base(2, CardType.Attack, CardRarity.Rare, TargetType.None)
    {
    }

    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"res://Akuila123/images/card_portraits/{GetType().Name}.png"
    );

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(21m, ValueProp.Move),
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 1. 对所有敌人造成伤害
        var combatState = Owner.Creature.CombatState;
        if (combatState == null)
            return;

        var aliveEnemies = combatState.Enemies?
            .Where(e => e.IsAlive)
            .ToList();

        if (aliveEnemies != null && aliveEnemies.Count > 0)
        {
            _ = await CreatureCmd.Damage(
                choiceContext,
                aliveEnemies,
                DynamicVars.Damage.BaseValue,
                ValueProp.Move,
                Owner.Creature
            );
        }

        // 2. 移除右数第一个能力（最后一个 Power）
        var powers = Owner.Creature.Powers;
        if (powers.Count == 0)
            return;

        var rightmost = powers[^1]; // 最后一个元素
        if (rightmost is ModPowerTemplate modPower)
            await PowerCmd.Remove(modPower);
        else
            rightmost.SetAmount(0);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(7); // 21 → 28
    }
}
