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
using MegaCrit.Sts2.Core.ValueProps;
using PersonalMod.Debu999PersonalModCode.Powers;
using PersonalMod.PersonalModCode.CardKeywords;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Akuila123.Akuila123Code.Cards;

/// <summary>
/// 救赎的圣典 — 1费能力牌。
/// 吟唱2。谢幕曲：获得10点格挡，对所有敌人造成10点伤害，将一张救赎的圣殿加入手牌。
/// 升级：获得15点格挡，对所有敌人造成15点伤害，将一张救赎的圣殿+加入手牌。
/// </summary>
[RegisterCard(typeof(AkuilaCardPool))]
public class Temple : ModCardTemplate
{
    public Temple()
        : base(1, CardType.Power, CardRarity.Uncommon, TargetType.Self)
    {
    }

    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"res://Akuila123/images/card_portraits/{GetType().Name}.png"
    );

    protected override IEnumerable<string> RegisteredKeywordIds => [MyKeywords.Chant, MyKeywords.CurtainCall];
    
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("ChantCount", 2m),
        new BlockVar(10m, ValueProp.Unpowered),
        new DynamicVar("CurtainDamage", 10m),
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var count = (int)DynamicVars["ChantCount"].BaseValue;
        var blockAmount = DynamicVars.Block.BaseValue;
        var damageAmount = (int)DynamicVars["CurtainDamage"].BaseValue;
        var upgraded = CurrentUpgradeLevel > 0;

        var power = await PowerCmd.Apply<TemplePower>(
            choiceContext,
            Owner.Creature,
            count,
            Owner.Creature,
            this
        );
        power.SetValues(blockAmount, damageAmount, upgraded);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Block.UpgradeValueBy(5);   // 10 → 15
        DynamicVars["CurtainDamage"].UpgradeValueBy(5); // 10 → 15
    }
}
