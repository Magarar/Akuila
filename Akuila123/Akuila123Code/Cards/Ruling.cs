using System;
using System.Linq;
using System.Threading.Tasks;
using Akuila123.Akuila123Code.CardPools;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using PersonalMod.Debu999PersonalModCode.Extensions;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Akuila123.Akuila123Code.Cards;

/// <summary>
/// 裁决 — X费技能牌。
/// 选择手牌中的一张能力牌，将其打出X次。
/// 升级：改为X+1次。
/// </summary>
[RegisterCard(typeof(AkuilaCardPool))]
public class Ruling : ModCardTemplate
{
    public Ruling()
        : base(0, CardType.Skill, CardRarity.Uncommon, TargetType.Self, true)
    {
    }

    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"res://Akuila123/images/card_portraits/{GetType().Name}.png"
    );

    protected override bool HasEnergyCostX => true;

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var xValue = this.ResolveEnergyXValue();

        var playCount = xValue + (IsUpgraded ? 1 : 0);

        if (playCount <= 0)
            return;

        // 选择手牌中的一张能力牌
        var prefs = new CardSelectorPrefs(SelectionScreenPrompt, 1);
        var selected = (await CardSelectCmd.FromHand(
            choiceContext, Owner, prefs,
            (Func<CardModel, bool>)(card => card.Type == CardType.Power || card is ICrystallizeCard {IsCrystallizeMode:true}),
            (AbstractModel)this
        )).ToList();

        if (selected.Count == 0)
            return;

        var targetCard = selected[0];

        List<CardModel> plays = new();
        plays.Add(targetCard);
        for (int i = 1; i < playCount; i++)
        {
            var copy = targetCard.CreateClone();
            plays.Add(copy);
        }
        
        foreach (var play in plays)
        {
            await CardPileCmd.Add(play, PileType.Play);
        }

        foreach (var play in plays)
        {
            await CardCmd.AutoPlay(choiceContext, play, null);
        }
    }

    protected override void OnUpgrade()
    {
        // 升级：打出次数改为 X+1（由 OnPlay 中 playCount 控制）
    }
}
