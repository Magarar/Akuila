using System.Linq;
using System.Threading.Tasks;
using Akuila123.Akuila123Code.Extensions;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Akuila123.Akuila123Code.Powers;

/// <summary>
/// 结缘樱树下 — 每回合开始时选择一张打出过的能力牌，复制加入手牌。
/// </summary>
[RegisterPower]
public class SakuraPower : ModPowerTemplate
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override PowerInstanceType InstanceType => PowerInstanceType.None;

    public override PowerAssetProfile AssetProfile => new(
        IconPath: $"res://Akuila123/images/powers/{GetType().Name}.png",
        BigIconPath: $"res://Akuila123/images/powers/big/{GetType().Name}.png"
    );

    /// <summary>
    /// 玩家回合开始时，选择一张本场战斗中打出过的能力牌，复制加入手牌。
    /// </summary>
    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (Owner == null)
            return;

        var powerCards = PowerTracker.PlayedPowerCards;
        if (powerCards.Count == 0)
            return;

        var prefs = new CardSelectorPrefs(SelectionScreenPrompt, Amount);
        var selected = await CardSelectCmd.FromSimpleGrid(choiceContext, powerCards, player, prefs);

        foreach (var card in selected)
        {
            var copy = card.CreateClone();
            await CardPileCmd.AddGeneratedCardToCombat(copy, PileType.Hand, player);
        }
    }
}
