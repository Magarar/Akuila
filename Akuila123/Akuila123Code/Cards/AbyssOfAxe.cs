using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Akuila123.Akuila123Code.CardPools;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Akuila123.Akuila123Code.Cards;

/// <summary>
/// 天斧深渊 — 1费技能牌，稀有。
/// 从3张其他角色的随机能力牌中选择1张加入手牌，本回合免费打出。
/// 升级：从3张升级过的能力牌中选择。消耗。
/// </summary>
[RegisterCard(typeof(AkuilaCardPool))]
public class AbyssOfAxe : ModCardTemplate
{
    public AbyssOfAxe()
        : base(1, CardType.Skill, CardRarity.Rare, TargetType.Self)
    {
    }

    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"res://Akuila123/images/card_portraits/{GetType().Name}.png"
    );

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 1. 收集其他角色的卡池
        var pools = Owner.UnlockState.CharacterCardPools.ToList();
        if (pools.Count > 1)
            pools.Remove(Owner.Character.CardPool);

        // 2. 从这些池中获取所有能力牌（去重），用工厂生成战斗实例
        var powerCards = pools
            .SelectMany(p => p.AllCards)
            .Where(c => c.Type == CardType.Power);

        var cardOptions = CardFactory
            .GetDistinctForCombat(Owner, powerCards, 3, Owner.RunState.Rng.CombatCardGeneration)
            .ToList();

        if (cardOptions.Count == 0)
            return;

        // 3. 升级时逐一升级每张候选卡牌
        if (IsUpgraded)
        {
            foreach (var card in cardOptions)
                CardCmd.Upgrade(card);
        }

        // 4. 让玩家选择一张
        var chosen = await CardSelectCmd.FromChooseACardScreen(
            choiceContext,
            cardOptions,
            Owner,
            canSkip: true
        );

        if (chosen == null)
            return;

        // 5. 设为本回合免费，加入手牌
        chosen.SetToFreeThisTurn();
        _ = await CardPileCmd.AddGeneratedCardToCombat(chosen, PileType.Hand, Owner);
    }

    protected override void OnUpgrade()
    {
        // 升级效果由 OnPlay 中的 IsUpgraded 分支控制
    }
}
