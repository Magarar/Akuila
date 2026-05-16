using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Akuila123.Akuila123Code.CardPools;
using Akuila123.Akuila123Code.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Powers;
using PersonalMod.Debu999PersonalModCode.Extensions;
using PersonalMod.PersonalModCode.CardKeywords;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Akuila123.Akuila123Code.Cards;

/// <summary>
/// 思念的《力量》 — 2费能力牌。
/// 所有敌人获得2层虚弱，失去2点力量。吟唱3：所有敌人获得1层虚弱，失去一点力量。
/// 激奏0：所有敌人获得1层虚弱。
/// 升级：吟唱5。
/// </summary>
[RegisterCard(typeof(AkuilaCardPool))]
public class Strength : ModCardTemplate, IAccelerateCard
{
    // ===== 激奏配置 =====
    public int BaseCost => 2;
    public int AccelCost => 0;
    public bool IsAccelerateMode { get; set; }

    public override CardType Type => IsAccelerateMode? CardType.Skill : CardType.Power;
    public override TargetType TargetType => IsAccelerateMode? TargetType.AllEnemies : TargetType.Self;

    protected override IEnumerable<string> RegisteredKeywordIds => [MyKeywords.Accelerate, MyKeywords.Chant];

    public Strength()
        : base(2, CardType.Power, CardRarity.Uncommon, TargetType.Self)
    {
    }

    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"res://Akuila123/images/card_portraits/{GetType().Name}.png"
    );

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("ChantCount", 3m),
        new DynamicVar("AccelCost", 0m),
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var combatState = this.CombatState;
        var aliveEnemies = combatState?.Enemies?
            .Where(e => e.IsAlive)
            .ToList();

        if (IsAccelerateMode&&!cardPlay.IsAutoPlay)
        {
            // 激奏模式：所有敌人获得1层虚弱
            if (aliveEnemies != null && aliveEnemies.Count > 0)
            {
                _ = await PowerCmd.Apply<WeakPower>(choiceContext, aliveEnemies, 1, Owner.Creature, this, false);
            }
            IsAccelerateMode = false;
            return;
        }

        // 正常模式：所有敌人获得2层虚弱，失去2点力量
        if (aliveEnemies != null && aliveEnemies.Count > 0)
        {
            _ = await PowerCmd.Apply<WeakPower>(choiceContext, aliveEnemies, 2, Owner.Creature, this, false);
            _ = await PowerCmd.Apply<StrengthPower>(choiceContext, aliveEnemies, -2, Owner.Creature, this, false);
        }

        // 施加吟唱能力
        var count = (int)DynamicVars["ChantCount"].BaseValue;
        _ = await PowerCmd.Apply<StrengthChantPower>(
            choiceContext,
            Owner.Creature,
            count,
            Owner.Creature,
            this
        );
    }

    protected override void OnUpgrade()
    {
        DynamicVars["ChantCount"].UpgradeValueBy(2); // 3 → 5
    }
}
