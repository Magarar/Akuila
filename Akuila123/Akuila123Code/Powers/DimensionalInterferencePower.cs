using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Random;
using PersonalMod.Debu999PersonalModCode.Extensions;
using PersonalMod.Debu999PersonalModCode.Powers;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Akuila123.Akuila123Code.Powers;

/// <summary>
/// 次元干涉 — 吟唱能力。归零时（谢幕曲）随机升级牌组中的一张牌。
/// </summary>
[RegisterPower]
public class DimensionalInterferencePower : ChantPower, IRemovablePower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override PowerInstanceType InstanceType => PowerInstanceType.Instanced;

    public override PowerAssetProfile AssetProfile => new(
        IconPath: $"res://Akuila123/images/powers/{GetType().Name}.png",
        BigIconPath: $"res://Akuila123/images/powers/big/{GetType().Name}.png"
    );

    /// <summary>
    /// 吟唱本身每回合无额外效果。
    /// </summary>
    public override Task OnChantTrigger(PlayerChoiceContext choiceContext)
        => Task.CompletedTask;

    Task IRemovablePower.OnRemoved() => OnRemoved();

    /// <summary>
    /// 谢幕曲：立刻随机升级牌组中的一张牌。
    /// </summary>
    protected async Task OnRemoved()
    {
        if (Owner == null)
            return;

        var combatState = Owner.CombatState;
        if (combatState == null)
            return;

        var player = combatState.Players?.FirstOrDefault();
        if (player == null)
            return;

        // 获取牌组
        var deckPile = PileType.Deck.GetPile(player);
        if (deckPile == null)
            return;

        var cardsInDeck = deckPile.Cards.ToList();
        var upgradable = cardsInDeck
            .Where(c => c.CurrentUpgradeLevel < c.MaxUpgradeLevel)
            .ToList();

        if (upgradable.Count == 0)
            return;

        // 随机升级一张
        var target = Rng.Chaotic.NextItem(upgradable);
        CardCmd.Upgrade(target);
    }
}
