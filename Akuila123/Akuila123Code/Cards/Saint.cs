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
using MegaCrit.Sts2.Core.ValueProps;
using PersonalMod.Debu999PersonalModCode.Powers;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Akuila123.Akuila123Code.Cards;

/// <summary>
/// 纯白圣女 — 3费技能牌。
/// 获得12点格挡。所有手牌造成的伤害+6，获得的格挡+6，所有吟唱计数+6。
/// 升级：获得15点格挡，数值+9。
/// </summary>
[RegisterCard(typeof(AkuilaCardPool))]
public class Saint : ModCardTemplate
{
    public Saint()
        : base(2, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
    }

    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"res://Akuila123/images/card_portraits/{GetType().Name}.png"
    );

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new BlockVar(12m, ValueProp.Unpowered),
        new DynamicVar("BuffAmount", 6m),
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var buffAmount = (int)DynamicVars["BuffAmount"].BaseValue;

        // 1. 获得格挡
        _ = await CreatureCmd.GainBlock(
            Owner.Creature,
            DynamicVars.Block.BaseValue,
            ValueProp.Unpowered,
            cardPlay
        );

        // 2. 使所有手牌的伤害和格挡 +buffAmount
        var handPile = PileType.Hand.GetPile(Owner);
        var handCards = handPile?.Cards.ToList() ?? [];

        foreach (var card in handCards)
        {
            if (card.DynamicVars.TryGetValue("Damage",out var damageVar))
                damageVar.BaseValue += buffAmount;
            if (card.DynamicVars.TryGetValue("Block",out var blockVar))
                blockVar.BaseValue += buffAmount;
        }

        // 3. 所有吟唱计数 +buffAmount
        var chantPowers = Owner.Creature.Powers
            .OfType<ChantPower>()
            .ToList();

        foreach (var chant in chantPowers)
        {
            chant.SetAmount(chant.Amount + buffAmount);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Block.UpgradeValueBy(3);  // 12 → 15
        DynamicVars["BuffAmount"].UpgradeValueBy(3); // 6 → 9
    }
}
