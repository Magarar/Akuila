using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Akuila123.Akuila123Code.CardPools;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.ValueProps;
using PersonalMod.Debu999PersonalModCode.Extensions;
using PersonalMod.PersonalModCode.CardKeywords;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Akuila123.Akuila123Code.Cards;

/// <summary>
/// 射电暴之音 — 2费攻击牌。
/// 造成4点伤害 4次。
/// 激奏0：造成0点伤害 4次（享受力量加成）。
/// 升级：6次。
/// </summary>
[RegisterCard(typeof(AkuilaCardPool))]
public class Electron : ModCardTemplate, IOverchargeCard
{
    // ===== 激奏配置 =====
    public int BaseCost => 1;
    public int PlusedCost => 4;
    public int PlusedDamage => 4;
    public bool IsOverchargedMode { get; set; }

    public override CardType Type => CardType.Attack;
    public override TargetType TargetType => TargetType.AnyEnemy;

    protected override IEnumerable<string> RegisteredKeywordIds => [MyKeywords.Overcharge];

    public Electron()
        : base(1, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy)
    {
    }

    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"res://Akuila123/images/card_portraits/{GetType().Name}.png"
    );

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(13, ValueProp.Move),
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, nameof(cardPlay.Target));

        var hitCount = IsOverchargedMode ? 4 : 1;
        var baseDamage = DynamicVars.Damage.BaseValue;
        
        for (var i = 0; i < hitCount; i++)
        {
            _ = await DamageCmd.Attack(baseDamage)
                .FromCard(this)
                .Targeting(cardPlay.Target)
                .WithHitFx("vfx/vfx_attack_blunt", tmpSfx: "blunt_attack.mp3")
                .Execute(choiceContext);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(5);
    }
}
