using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Akuila123.Akuila123Code.CardPools;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Random;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Akuila123.Akuila123Code.Cards;

/// <summary>
/// 天书深渊 — 1费攻击牌。
/// 如果能力数大于0，随机移除一个BUFF，对所有敌人造成14点伤害，并将这张牌返回手牌。
/// 升级：造成21点伤害。
/// </summary>
[RegisterCard(typeof(AkuilaCardPool))]
public class AbyssOfBook : ModCardTemplate
{
    public AbyssOfBook()
        : base(1, CardType.Attack, CardRarity.Rare, TargetType.Self)
    {
    }

    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"res://Akuila123/images/card_portraits/{GetType().Name}.png"
    );

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(14m, ValueProp.Move),
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 1. 检查是否有 Buff
        var buffs = Owner.Creature.Powers
            .Where(p => p.Type == PowerType.Buff)
            .ToList();

        if (buffs.Count == 0)
            return;

        // 2. 随机移除一个 BUFF
        var targetBuff = Rng.Chaotic.NextItem(buffs);
        if (targetBuff is ModPowerTemplate modPower)
            await PowerCmd.Remove(modPower);
        else
            targetBuff.SetAmount(0);

        // 3. 对所有敌人造成伤害
        var combatState = this.CombatState;
        var aliveEnemies = combatState?.Enemies?
            .Where(e => e.IsAlive)
            .ToList();

        if (aliveEnemies != null && aliveEnemies.Count > 0)
        {
            _ = await CreatureCmd.Damage(
                choiceContext,
                aliveEnemies,
                DynamicVars.Damage.BaseValue,
                ValueProp.Unpowered,
                Owner.Creature
            );
        }

        // 4. 返回手牌（将本体移回手牌）
        await CardPileCmd.Add(this, PileType.Hand);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(7); // 14 → 21
    }
}
