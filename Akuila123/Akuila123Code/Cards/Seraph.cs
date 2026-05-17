using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Akuila123.Akuila123Code.CardPools;
using Akuila123.Akuila123Code.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Random;
using MegaCrit.Sts2.Core.ValueProps;
using PersonalMod.Debu999PersonalModCode.Extensions;
using PersonalMod.Debu999PersonalModCode.Powers;
using PersonalMod.PersonalModCode.CardKeywords;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Akuila123.Akuila123Code.Cards;

/// <summary>
/// 炽天使 — 2费攻击牌。
/// 造成18点伤害。结晶1：吟唱3：谢幕曲：将一张无结晶的炽天使加入手牌。
/// </summary>
[RegisterCard(typeof(AkuilaCardPool))]
public class Seraph : ModCardTemplate, ICrystallizeCard
{
    // ===== 结晶配置 =====
    public int BaseCost => 2;
    public int CrystallizeCost => 1;
    public bool IsCrystallizeMode { get; set; }

    public override CardType Type => IsCrystallizeMode ? CardType.Power : CardType.Attack;
    public override TargetType TargetType => IsCrystallizeMode ? TargetType.Self : TargetType.AnyEnemy;

    protected override IEnumerable<string> RegisteredKeywordIds => [MyKeywords.Crystallize, MyKeywords.Chant, MyKeywords.CurtainCall];

    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [HoverTipFactory.FromCard<SeraphToken>()];

    public Seraph()
        : base(2, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
    {
    }

    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"res://Akuila123/images/card_portraits/{GetType().Name}.png"
    );

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(18m, ValueProp.Move),
        new DynamicVar("ChantCount", 3m),
        new DynamicVar("CrystallizeCost", 1m),
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (IsCrystallizeMode&&!cardPlay.IsAutoPlay)
        {
            // 结晶模式：施加吟唱+谢幕曲能力
            var count = (int)DynamicVars["ChantCount"].BaseValue;
            var upgraded = CurrentUpgradeLevel > 0;

            var power = await PowerCmd.Apply<SeraphChantPower>(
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
            var target = cardPlay.Target;
            if (target == null)
            {
                var aliveEnemies = CombatState?.Enemies?.Where(e => e.IsAlive).ToList();
                if (aliveEnemies != null && aliveEnemies.Count > 0)
                    target = Rng.Chaotic.NextItem(aliveEnemies);
            }

            if (target == null)
                return;

            _ = await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
                .FromCard(this)
                .Targeting(target)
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
