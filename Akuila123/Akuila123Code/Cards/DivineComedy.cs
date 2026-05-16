using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Akuila123.Akuila123Code.CardPools;
using Akuila123.Akuila123Code.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.ValueProps;
using PersonalMod.Debu999PersonalModCode.Extensions;
using PersonalMod.Debu999PersonalModCode.Powers;
using PersonalMod.PersonalModCode.CardKeywords;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Akuila123.Akuila123Code.Cards;

/// <summary>
/// 神曲 — 3费攻击牌。
/// 造成18点伤害。结晶2：吟唱3：打出一张神曲。
/// 升级：造成24点伤害。
/// </summary>
[RegisterCard(typeof(AkuilaCardPool))]
public class DivineComedy : ModCardTemplate, ICrystallizeCard
{
    // ===== 结晶配置 =====
    public int BaseCost => 3;
    public int CrystallizeCost => 2;
    public bool IsCrystallizeMode { get; set; }

    public override CardType Type => IsCrystallizeMode ? CardType.Power : CardType.Attack;
    public override TargetType TargetType => IsCrystallizeMode ? TargetType.Self : TargetType.AnyEnemy;

    protected override IEnumerable<string> RegisteredKeywordIds => [MyKeywords.Crystallize, MyKeywords.Chant];

    public DivineComedy()
        : base(3, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
    }

    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"res://Akuila123/images/card_portraits/{GetType().Name}.png"
    );

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(18m, ValueProp.Move),
        new DynamicVar("ChantCount", 3m),
        new DynamicVar("CrystallizeCost", 2m),
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (IsCrystallizeMode && !cardPlay.IsAutoPlay)
        {
            // 结晶模式：施加吟唱能力（每次触发打出一张神曲）
            var count = (int)DynamicVars["ChantCount"].BaseValue;
            var upgraded = CurrentUpgradeLevel > 0;

            var power = await PowerCmd.Apply<DivineComedyChantPower>(
                choiceContext,
                Owner.Creature,
                count,
                Owner.Creature,
                this
            );
            power.SetUpgraded(upgraded);
            IsCrystallizeMode = false;
        }
        else
        {
            // 正常模式：造成伤害
            ArgumentNullException.ThrowIfNull(cardPlay.Target, nameof(cardPlay.Target));

            _ = await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
                .FromCard(this)
                .Targeting(cardPlay.Target)
                .WithHitFx("vfx/vfx_attack_blunt", tmpSfx: "blunt_attack.mp3")
                .Execute(choiceContext);
        }
    }

    protected override void OnUpgrade()
    {
        // 伤害 18 → 24
        DynamicVars.Damage.UpgradeValueBy(6);
    }
}
