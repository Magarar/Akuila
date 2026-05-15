using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Akuila123.Akuila123Code.CardPools;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Random;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Akuila123.Akuila123Code.Cards;

/// <summary>
/// 银心皇权 — 1费攻击牌，造成伤害并随机增加一个Buff计数
/// </summary>
[RegisterCard(typeof(AkuilaCardPool))]
public class SilverHeart : ModCardTemplate
{
    /// <summary>
    /// 升级时Buff增量 +1（基础1 → 升级2）
    /// </summary>
    private const int BuffIncrementUpgrade = 1;

    public SilverHeart()
        : base(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
    {
    }

    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"res://Akuila123/images/card_portraits/{GetType().Name}.png"
    );

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(9m, ValueProp.Move),
        new DynamicVar("BuffIncrement", 1m),
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, nameof(cardPlay.Target));

        // 1. 造成伤害
        _ = await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this)
            .Targeting(cardPlay.Target)
            .WithHitFx("vfx/vfx_attack_blunt", tmpSfx: "blunt_attack.mp3")
            .Execute(choiceContext);

        // 2. 获取玩家身上的所有Buff，随机选一个增加计数
        var buffs = Owner.Creature.Powers
            .Where(p => p is { Type: PowerType.Buff, StackType: PowerStackType.Counter } && p.Amount > 0)
            .ToList();

        if (buffs.Count == 0)
            return;

        var selectedBuff = Rng.Chaotic.NextItem(buffs);
        var increment = (int)DynamicVars["BuffIncrement"].BaseValue;
        selectedBuff?.SetAmount(selectedBuff.Amount + increment);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(2);
        DynamicVars["BuffIncrement"].UpgradeValueBy(BuffIncrementUpgrade);
    }
}
