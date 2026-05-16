using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Akuila123.Akuila123Code.CardPools;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Akuila123.Akuila123Code.Cards;

/// <summary>
/// 紧急救治证 — 1费技能牌。
/// 选择一张牌，变化为燃料。
/// </summary>
[RegisterCard(typeof(AkuilaCardPool))]
public class FirstAid : ModCardTemplate
{
    public FirstAid()
        : base(1, CardType.Skill, CardRarity.Common, TargetType.Self)
    {
    }

    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"res://Akuila123/images/card_portraits/{GetType().Name}.png"
    );
    
    protected override IEnumerable<IHoverTip> AdditionalHoverTips => [HoverTipFactory.FromCard<Fuel>()];


    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var source = this;
        CardSelectorPrefs prefs =  new CardSelectorPrefs(SelectionScreenPrompt, 1);
        // 1. 选择一张手牌
        CardModel ecard = (await CardSelectCmd.FromHand(choiceContext, source.Owner, prefs, (Func<CardModel, bool>) null, (AbstractModel) source)).FirstOrDefault<CardModel>();

        if (ecard == null)
            return;
        
        CardModel card = (CardModel) source.CombatState.CreateCard<Fuel>(source.Owner);
        if (source.IsUpgraded)
            CardCmd.Upgrade(card);

        CardPileAddResult? nullable = await CardCmd.Transform(ecard, card);

    }

    protected override void OnUpgrade()
    {
        // 由 OnPlay 中 upgraded 标记控制生成 Fuel+
    }
}
