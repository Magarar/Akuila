using System.Linq;
using System.Threading.Tasks;
using Akuila123.Akuila123Code.Cards;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Akuila123.Akuila123Code.Powers;

/// <summary>
/// 裁神 — 每回合开始时将一张月影指环加入手牌。
/// </summary>
[RegisterPower]
public class CuttingGodPower : ModPowerTemplate
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    public override PowerInstanceType InstanceType => PowerInstanceType.Instanced;

    public override PowerAssetProfile AssetProfile => new(
        IconPath: $"res://Akuila123/images/powers/{GetType().Name}.png",
        BigIconPath: $"res://Akuila123/images/powers/big/{GetType().Name}.png"
    );

    /// <summary>
    /// 玩家回合开始时，将一张月影指环加入手牌。
    /// </summary>
    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (Owner == null)
            return;

        var combatState = Owner.CombatState;
        if (combatState == null)
            return;

        var ring = combatState.CreateCard<Ring>(player);
        await CardPileCmd.AddGeneratedCardToCombat(ring, PileType.Hand, player);
    }
}
