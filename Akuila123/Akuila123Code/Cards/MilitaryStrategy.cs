// MilitaryStrategy - 魔人军略
// 2费技能牌，稀有
// 效果：选取三张本场战斗中打出过的能力牌，将其复制加入手中

using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Akuila123.Akuila123Code.CardPools;
using Akuila123.Akuila123Code.Extensions;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Akuila123.Akuila123Code.Cards;

/// <summary>
/// 魔人军略 — 2费技能牌，稀有。
/// 选取三张本场战斗中打出过的能力牌，将其复制加入手中。
/// </summary>
[RegisterCard(typeof(AkuilaCardPool))]
public class MilitaryStrategy : ModCardTemplate
{
    public MilitaryStrategy()
        : base(2, CardType.Skill, CardRarity.Rare, TargetType.Self)
    {
    }
    
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("BuffIncrement", 3m),
    ];

    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"res://Akuila123/images/card_portraits/{GetType().Name}.png"
    );
    
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];


    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var allPlayed = PowerTracker.PlayedPowerCards;
        if (allPlayed.Count == 0)
            return;

        var selectCount = Math.Min((int)DynamicVars["BuffIncrement"].BaseValue, allPlayed.Count);

        // 弹出选择界面
        var prefs = new CardSelectorPrefs(SelectionScreenPrompt, selectCount);
        var selected = await CardSelectCmd.FromSimpleGrid(
            choiceContext,
            allPlayed,
            Owner,
            prefs
        );

        // 为每张选中的能力牌创建副本并加入手牌
        foreach (var card in selected)
        {
            var copy = card.CreateClone();
            await CardPileCmd.AddGeneratedCardToCombat(copy, PileType.Hand,Owner);
        }
    }

    protected override void OnUpgrade()
    {
        EnergyCost.SetCustomBaseCost(1);
    }
}
