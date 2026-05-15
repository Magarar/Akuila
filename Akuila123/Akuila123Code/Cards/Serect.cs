using System;
using System.Threading.Tasks;
using Akuila123.Akuila123Code.CardPools;
using Akuila123.Akuila123Code.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Nodes.Cards;
using MegaCrit.Sts2.Core.ValueProps;
using PersonalMod.Debu999PersonalModCode.Extensions;
using PersonalMod.Debu999PersonalModCode.Powers;
using PersonalMod.PersonalModCode.CardKeywords;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Akuila123.Akuila123Code.Cards;

/// <summary>
/// 瓦雷弗尔的秘密 — 2费攻击牌。
/// 造成21点伤害。结晶0：谢幕曲，对随机一名敌人造成21点伤害。
/// </summary>
[RegisterCard(typeof(AkuilaCardPool))]
public class Serect : ModCardTemplate, ICrystallizeCard
{
    // ===== 结晶配置 =====
    public CardType originalType => CardType.Attack;
    public int BaseCost => 2;
    public int CrystallizeCost => 0;
    public bool IsCrystallizeMode { get; set; }

    public override TargetType TargetType => IsCrystallizeMode ? TargetType.Self : TargetType.AnyEnemy;

    public override CardType Type => IsCrystallizeMode ? CardType.Power : originalType;

    protected override IEnumerable<string> RegisteredKeywordIds => [MyKeywords.Crystallize, MyKeywords.CurtainCall];

    public Serect()
        : base(2, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
    {
    }

    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"res://Akuila123/images/card_portraits/{GetType().Name}.png"
    );

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(17m, ValueProp.Move),
        new DynamicVar("CrystallizeCost", 0m),
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (IsCrystallizeMode&&!cardPlay.IsAutoPlay)
        {
            // 结晶模式：施加谢幕曲能力

            var power = await PowerCmd.Apply<SerectCurtainPower>(
                choiceContext,
                Owner.Creature,
                1,    // Amount=1（1次后移除）
                Owner.Creature,
                this
            );
            power.SetDamage(DynamicVars.Damage.BaseValue);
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
        // 基础伤害 17 → 22（谢幕曲伤害同步提升）
        DynamicVars.Damage.UpgradeValueBy(5);
    }
}
