using System.Collections.Generic;
using System.Threading.Tasks;
using Akuila123.Akuila123Code.CardPools;
using Akuila123.Akuila123Code.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Saves.Runs;
using PersonalMod.Debu999PersonalModCode.Powers;
using PersonalMod.PersonalModCode.CardKeywords;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Akuila123.Akuila123Code.Cards;

/// <summary>
/// 天剑授予 — 1费能力牌，稀有。
/// 吟唱2：对随机一名敌人造成6点不可格挡伤害。
/// 使卡组中的天剑授予在本局游戏中造成的伤害+2。
/// 升级：伤害+3。
/// </summary>
[RegisterCard(typeof(AkuilaCardPool))]
public class BladeAward : ModCardTemplate
{
    private const string IncreaseKey = "Increase";

    private int _currentDamage = 6;
    private int _increasedDamage;

    [SavedProperty]
    public int CurrentDamage
    {
        get => _currentDamage;
        set
        {
            this.AssertMutable();
            _currentDamage = value;
            DynamicVars["ChantDamage"].BaseValue = _currentDamage;
        }
    }

    [SavedProperty]
    public int IncreasedDamage
    {
        get => _increasedDamage;
        set
        {
            this.AssertMutable();
            _increasedDamage = value;
        }
    }

    public BladeAward()
        : base(1, CardType.Power, CardRarity.Rare, TargetType.Self)
    {
    }

    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"res://Akuila123/images/card_portraits/{GetType().Name}.png"
    );

    protected override IEnumerable<string> RegisteredKeywordIds => [MyKeywords.Chant];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("ChantCount", 2m),
        new DynamicVar("ChantDamage", CurrentDamage),
        new DynamicVar(IncreaseKey, 2m),
    ];

    /// <summary>
    /// 增加永久伤害加成（参照 GeneticAlgorithm.BuffFromPlay）。
    /// </summary>
    public void IncreaseBonusDamage(int amount)
    {
        IncreasedDamage += amount;
        CurrentDamage = 6 + IncreasedDamage;
        MainFile.Logger.Info($"IncreaseBonusDamage: {CurrentDamage}");
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var chantCount = (int)DynamicVars["ChantCount"].BaseValue;

        var power = await PowerCmd.Apply<BladeAwardChantPower>(
            choiceContext,
            Owner.Creature,
            chantCount,
            Owner.Creature,
            this
        );
        power.SetSourceCard(this, DynamicVars["ChantDamage"].BaseValue, DynamicVars[IncreaseKey].BaseValue);
    }

    protected override void OnUpgrade()
    {
        DynamicVars[IncreaseKey].UpgradeValueBy(1); // 2 → 3
    }
}
