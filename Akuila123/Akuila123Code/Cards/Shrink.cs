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
/// 忧虑缩小 — 1费技能牌。
/// 所有敌人获得1层虚弱，获得8点格挡。消耗。
/// 谢幕曲：将一张恶意扩大加入手牌。
/// 升级：2层虚弱，11点格挡。将一张恶意扩大+加入手牌。
/// </summary>
[RegisterCard(typeof(AkuilaCardPool))]
public class Shrink : ModCardTemplate
{
    public Shrink()
        : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
    }

    public override bool GainsBlock => true;

    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"res://Akuila123/images/card_portraits/{GetType().Name}.png"
    );

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override IEnumerable<string> RegisteredKeywordIds => [MyKeywords.CurtainCall];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("WeakCount", 1m),
        new BlockVar(8m, ValueProp.Move),
    ];
    
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [HoverTipFactory.FromCard<Large>()];


    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var combatState = this.CombatState;
        var aliveEnemies = combatState?.Enemies?
            .Where(e => e.IsAlive)
            .ToList();

        if (aliveEnemies != null && aliveEnemies.Count > 0)
        {
            // 1. 所有敌人获得虚弱
            _ = await PowerCmd.Apply<WeakPower>(
                choiceContext, aliveEnemies, (int)DynamicVars["WeakCount"].BaseValue, Owner.Creature, this, false
            );
        }

        // 2. 获得格挡
        _ = await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, cardPlay);

        // 3. 施加谢幕曲能力（吟唱1，归零时将一张恶意扩大加入手牌）
        var upgraded = IsUpgraded;
        var power = await PowerCmd.Apply<ShrinkCurtainPower>(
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
        DynamicVars["WeakCount"].UpgradeValueBy(1); // 1 → 2
        DynamicVars.Block.UpgradeValueBy(3);         // 8 → 11
    }
}
