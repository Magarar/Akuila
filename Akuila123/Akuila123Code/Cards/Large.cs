using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Akuila123.Akuila123Code.CardPools;
using Akuila123.Akuila123Code.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using PersonalMod.Debu999PersonalModCode.Powers;
using PersonalMod.PersonalModCode.CardKeywords;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Akuila123.Akuila123Code.Cards;

/// <summary>
/// 恶意扩大 — 1费攻击牌。
/// 所有敌人获得1层易伤，对所有敌人造成9点伤害。消耗。
/// 谢幕曲：将一张忧虑缩小加入手牌。
/// 升级：2层易伤，13点伤害。将一张忧虑缩小+加入手牌。
/// </summary>
[RegisterCard(typeof(AkuilaCardPool))]
public class Large : ModCardTemplate
{
    public Large()
        : base(1, CardType.Attack, CardRarity.Uncommon, TargetType.AllEnemies)
    {
    }

    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"res://Akuila123/images/card_portraits/{GetType().Name}.png"
    );

    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [HoverTipFactory.FromCard<Shrink>()];

    
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override IEnumerable<string> RegisteredKeywordIds => [MyKeywords.CurtainCall];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("VulnCount", 1m),
        new DamageVar(9m, ValueProp.Move),
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var combatState = this.CombatState;
        var aliveEnemies = combatState?.Enemies?
            .Where(e => e.IsAlive)
            .ToList();

        if (aliveEnemies != null && aliveEnemies.Count > 0)
        {
            // 1. 所有敌人获得易伤
            _ = await PowerCmd.Apply<VulnerablePower>(
                choiceContext, aliveEnemies, (int)DynamicVars["VulnCount"].BaseValue, Owner.Creature, this, false
            );

            // 2. 对所有敌人造成伤害
            _ = await CreatureCmd.Damage(
                choiceContext,
                aliveEnemies,
                DynamicVars.Damage.BaseValue,
                ValueProp.Unpowered,
                Owner.Creature
            );
        }

        // 3. 施加谢幕曲能力（吟唱1，归零时将一张忧虑缩小加入手牌）
        var upgraded = IsUpgraded;
        var power = await PowerCmd.Apply<LargeCurtainPower>(
            choiceContext,
            Owner.Creature,
            1,
            Owner.Creature,
            this
        );
        power.SetUpgraded(upgraded);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["VulnCount"].UpgradeValueBy(1); // 1 → 2
        DynamicVars.Damage.UpgradeValueBy(4);        // 9 → 13
    }
}
