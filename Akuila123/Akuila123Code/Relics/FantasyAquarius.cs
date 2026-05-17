using System.Threading.Tasks;
using Akuila123.Akuila123Code.CardPools;
using Akuila123.Akuila123Code.Extensions;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.RelicPools;
using PersonalMod.Debu999PersonalModCode.Extensions;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Akuila123.Akuila123Code.Relics;

/// <summary>
/// 空想星灵·水瓶 — Boss遗物。
/// 回合开始时，随机将本场战斗打出过的1张能力牌加入手牌，使其本回合免费。
/// </summary>
[RegisterRelic(typeof(SharedRelicPool))]
public class FantasyAquarius : ModRelicTemplate
{
    public override RelicRarity Rarity => RelicRarity.Starter;

    public override RelicAssetProfile AssetProfile => new(
        IconPath: $"res://Akuila123/images/relics/{GetType().Name}.png",
        BigIconPath: $"res://Akuila123/images/relics/big/{GetType().Name}.png",
        IconOutlinePath: $"res://Akuila123/images/relics/{GetType().Name}.png"
    );

    /// <summary>
    /// 玩家回合开始时，随机复制一张本场战斗打出过的能力牌，本回合免费加入手牌。
    /// </summary>
    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (Owner == null)
            return;

        var randomPower = PowerTracker.GetRandomPower();
        if (randomPower == null)
            return;

        var copy = randomPower.CreateClone();
        copy.SetToFreeThisTurn();

        await CardPileCmd.Add(copy, PileType.Hand);
        Flash();
    }
}
