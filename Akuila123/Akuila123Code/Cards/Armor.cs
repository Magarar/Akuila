using System.Collections.Generic;
using System.Threading.Tasks;
using Akuila123.Akuila123Code.CardPools;
using Akuila123.Akuila123Code.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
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
/// 遁甲天书 — 2费能力牌，稀有。
/// 吟唱2：获得9点覆甲。
/// 激奏1：获得3点覆甲。
/// 升级：获得12点覆甲。激奏1：获得5点覆甲。
/// </summary>
[RegisterCard(typeof(AkuilaCardPool))]
public class Armor : ModCardTemplate, IAccelerateCard
{
    // ===== 激奏配置 =====
    public int BaseCost => 2;
    public int AccelCost => 1;
    public bool IsAccelerateMode { get; set; }

    public override CardType Type => IsAccelerateMode ? CardType.Skill : CardType.Power;
    public override TargetType TargetType => TargetType.Self;

    protected override IEnumerable<string> RegisteredKeywordIds => [MyKeywords.Accelerate, MyKeywords.Chant];

    public Armor()
        : base(2, CardType.Power, CardRarity.Rare, TargetType.Self)
    {
    }

    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"res://Akuila123/images/card_portraits/{GetType().Name}.png"
    );

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("ChantCount", 2m),
        new DynamicVar("PlatingAmount", 9m),
        new DynamicVar("AccelArmor", 3m),
        new DynamicVar("AccelCost", 1m),
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (IsAccelerateMode && !cardPlay.IsAutoPlay)
        {
            // 激奏模式：立即获得 3/5 点覆甲
            var accelArmor = (int)DynamicVars["AccelArmor"].BaseValue;
            _ = await PowerCmd.Apply<PlatingPower>(
                choiceContext, Owner.Creature, accelArmor, Owner.Creature, this
            );
            IsAccelerateMode = false;
            return;
        }

        // 正常模式：施加吟唱能力（谢幕曲触发时获得覆甲）
        var chantCount = (int)DynamicVars["ChantCount"].BaseValue;
        var platingAmount = (int)DynamicVars["PlatingAmount"].BaseValue;

        var power = await PowerCmd.Apply<ArmorChantPower>(
            choiceContext,
            Owner.Creature,
            chantCount,
            Owner.Creature,
            this
        );
        power.SetPlatingAmount(platingAmount);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["PlatingAmount"].UpgradeValueBy(3);  // 9 → 12
        DynamicVars["AccelArmor"].UpgradeValueBy(2);     // 3 → 5
    }
}
