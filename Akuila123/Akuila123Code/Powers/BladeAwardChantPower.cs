using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Random;
using MegaCrit.Sts2.Core.ValueProps;
using PersonalMod.Debu999PersonalModCode.Powers;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Akuila123.Akuila123Code.Powers;

/// <summary>
/// 天剑授予 — 吟唱能力。触发时对随机敌人造成伤害并累计永久伤害加成。
/// </summary>
[RegisterPower]
public class BladeAwardChantPower : ChantPower
{
    private CardModel _sourceCard;

    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override PowerInstanceType InstanceType => PowerInstanceType.Instanced;

    public override PowerAssetProfile AssetProfile => new(
        IconPath: $"res://Akuila123/images/powers/{GetType().Name}.png",
        BigIconPath: $"res://Akuila123/images/powers/big/{GetType().Name}.png"
    );
    
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(6,ValueProp.Unpowered),
        new DynamicVar("BuffAmount", 2m),
    ];

    public void SetSourceCard(CardModel card,decimal damage,decimal buffAmount)
    {
        DynamicVars.Damage.BaseValue = damage;
        DynamicVars["BuffAmount"].BaseValue = buffAmount;
        _sourceCard = card;
    }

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

        // 1. 对随机一名敌人造成不可格挡伤害
        var target = Rng.Chaotic.NextItem(aliveEnemies);
        _ = await CreatureCmd.Damage(
            choiceContext,
            [target],
            DynamicVars.Damage.BaseValue,
            ValueProp.Unpowered,
            Owner
        );

        // 2. 更新源卡的永久伤害加成（跨战斗保存，参照 GeneticAlgorithm 的 DeckVersion 同步模式）
        if (_sourceCard is Cards.BladeAward bladeAward)
        {
            var amount = (int)DynamicVars["BuffAmount"].BaseValue;
            bladeAward.IncreaseBonusDamage(amount);

            if (bladeAward.DeckVersion is Cards.BladeAward deckVersion)
                deckVersion.IncreaseBonusDamage(amount);
        }
        
    }
    
}
