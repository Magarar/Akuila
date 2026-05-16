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
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Powers;
using PersonalMod.Debu999PersonalModCode.Extensions;
using PersonalMod.PersonalModCode.CardKeywords;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Akuila123.Akuila123Code.Cards;

/// <summary>
/// 希露的海洋水晶 — 1费技能牌。
/// 消耗1张牌，选择一张使用过的能力牌加入手牌。
/// 激奏0：消耗1张牌。
/// </summary>
[RegisterCard(typeof(AkuilaCardPool))]
public class OceanCrystal : ModCardTemplate, IAccelerateCard
{
    // ===== 激奏配置 =====
    public int BaseCost => 1;
    public int AccelCost => 0;
    public bool IsAccelerateMode { get; set; }

    public override CardType Type => IsAccelerateMode ? CardType.Skill : CardType.Skill;
    public override TargetType TargetType => TargetType.Self;

    protected override IEnumerable<string> RegisteredKeywordIds => [MyKeywords.Accelerate];

    public OceanCrystal()
        : base(1, CardType.Skill, CardRarity.Common, TargetType.Self)
    {
    }

    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"res://Akuila123/images/card_portraits/{GetType().Name}.png"
    );

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("AccelCost", 0m),
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var source = this;
        // 1. 选择一张手牌消耗
        CardSelectorPrefs prefs = new CardSelectorPrefs(CardSelectorPrefs.ExhaustSelectionPrompt, 1);
        CardModel ecard = (await CardSelectCmd.FromHand(choiceContext, source.Owner, prefs, (Func<CardModel, bool>) null, (AbstractModel) source)).FirstOrDefault<CardModel>();
        if (ecard != null)
            await CardCmd.Exhaust(choiceContext, ecard);

        // 2. 激奏模式：只消耗，不做后续
        if (IsAccelerateMode&&!cardPlay.IsAutoPlay)
        {
            IsAccelerateMode = false;
            return;
        }

        // 3. 选择使用过的能力牌，复制加入手牌
        var allPlayed = PowerTracker.PlayedPowerCards;
        if (allPlayed.Count == 0)
            return;

        var upgraded = CurrentUpgradeLevel > 0;
        var powerPrefs = new CardSelectorPrefs(SelectionScreenPrompt, 1);
        var selected = await CardSelectCmd.FromSimpleGrid(choiceContext, allPlayed, Owner, powerPrefs);

        foreach (var card in selected)
        {
            var copy = card.CreateClone();
            if (upgraded)
            {
                copy.UpgradeInternal();
                copy.FinalizeUpgradeInternal();
            }
            await CardPileCmd.AddGeneratedCardToCombat(copy, PileType.Hand, Owner);
        }
    }

    protected override void OnUpgrade()
    {
        // 升级：复制的能力牌进入手牌时已升级（由 OnPlay 中 upgraded 标志控制）
    }
}
