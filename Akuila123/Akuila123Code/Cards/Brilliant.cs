using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Akuila123.Akuila123Code.CardPools;
using Akuila123.Akuila123Code.Extensions;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Akuila123.Akuila123Code.Cards;

/// <summary>
/// 天灯星璀 — 1费技能牌。
/// 获得6点格挡，选择一张使用过的能力牌加入手牌。消耗。
/// </summary>
[RegisterCard(typeof(AkuilaCardPool))]
public class Brilliant : ModCardTemplate
{
    public Brilliant()
        : base(1, CardType.Skill, CardRarity.Common, TargetType.Self)
    {
    }

    public override bool GainsBlock => true;

    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"res://Akuila123/images/card_portraits/{GetType().Name}.png"
    );

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override HashSet<CardTag> CanonicalTags => [CardTag.Defend];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new BlockVar(6m, ValueProp.Move),
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 1. 获得格挡
        _ = await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, cardPlay);

        // 2. 选择一张使用过的能力牌
        var allPlayed = PowerTracker.PlayedPowerCards;
        if (allPlayed.Count == 0)
            return;

        var prefs = new CardSelectorPrefs(SelectionScreenPrompt, 1);
        var selected = await CardSelectCmd.FromSimpleGrid(
            choiceContext,
            allPlayed,
            Owner,
            prefs
        );

        // 3. 将选中的能力牌复制加入手牌
        foreach (var card in selected)
        {
            var copy = card.CreateClone();
            await CardPileCmd.AddGeneratedCardToCombat(copy, PileType.Hand, Owner);
        }
    }

    protected override void OnUpgrade()
    {
        // 格挡 6 → 9
        DynamicVars.Block.UpgradeValueBy(3);
        // 移除消耗
        CardCmd.RemoveKeyword(this, CardKeyword.Exhaust);
    }
}
