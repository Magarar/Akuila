// Aquarius - 阿库莉亚的初始遗物
// 战斗开始时：将抽牌堆中一张随机能力牌放入手牌

using System.Linq;
using System.Threading.Tasks;
using Akuila123.Akuila123Code.CardPools;
using Akuila123.Akuila123Code.Characters;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Random;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Akuila123.Akuila123Code.Relics;

/// <summary>
/// 阿库莉亚的初始遗物。
/// 战斗开始时：将抽牌堆中一张随机能力牌放入手牌。
/// </summary>
[RegisterRelic(typeof(AkuilaRelicPool))]
[RegisterCharacterStarterRelic(typeof(AkuilaCharacter))]
public class Aquarius : ModRelicTemplate
{
    public override RelicRarity Rarity => RelicRarity.Starter;

    public override RelicAssetProfile AssetProfile => new(
        IconPath: "res://Akuila123/images/relics/Aquarius.png",
        BigIconPath: "res://Akuila123/images/relics/big/Aquarius.png",
        IconOutlinePath: "res://Akuila123/images/relics/big/Aquarius.png"
    );

    /// <summary>
    /// 战斗开始时：从抽牌堆随机取一张能力牌放入手牌。
    /// </summary>
    public override async Task BeforeCombatStart()
    {
        var drawPile = Owner.PlayerCombatState.DrawPile;
        if (drawPile == null)
            return;

        var powerCards = drawPile.Cards
            .Where(c => c.Type == CardType.Power)
            .ToList();

        if (powerCards.Count == 0)
            return;

        var target = Rng.Chaotic.NextItem(powerCards);
        await CardPileCmd.Add(target, PileType.Hand);
        Flash();
    }
}
