using System.Linq;
using System.Threading.Tasks;
using Akuila123.Akuila123Code.Extensions;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using PersonalMod.Debu999PersonalModCode.Extensions;
using PersonalMod.Debu999PersonalModCode.Powers;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Akuila123.Akuila123Code.Powers;

/// <summary>
/// 天晶授予 — 吟唱能力。
/// Amount 为吟唱剩余回合数（=1），归零触发时复制上回合最后打出的牌。
/// </summary>
[RegisterPower]
public class CrystalAwardChantPower : ChantPower
{
    private bool _upgraded;

    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;
    
    /// <summary>
    /// 每张吟唱独立计数，互不干扰。
    /// </summary>
    public override PowerInstanceType InstanceType => PowerInstanceType.Instanced;

    public override PowerAssetProfile AssetProfile => new(
        IconPath: $"res://Akuila123/images/powers/{GetType().Name}.png",
        BigIconPath: $"res://Akuila123/images/powers/big/{GetType().Name}.png"
    );

    public void SetUpgraded(bool upgraded) => _upgraded = upgraded;

    /// <summary>
    /// 吟唱归零时：复制上回合最后打出的牌，加入手牌。
    /// 升级后复制牌本回合免费。
    /// </summary>
    public override async Task OnChantTrigger(PlayerChoiceContext choiceContext)
    {
        if (Owner == null)
            return;

        var combatState = Owner.CombatState;
        if (combatState == null)
            return;

        var player = combatState.Players?.FirstOrDefault();
        if (player == null)
            return;

        var lastCard = CrystalAwardTracker.GetLastCardPlayedLastTurn();
        if (lastCard == null)
            return;

        var copy = lastCard.CreateClone();
        if (_upgraded)
        {
            copy.SetToFreeThisTurn();
        }

        await CardPileCmd.AddGeneratedCardToCombat(copy, PileType.Hand, player);
    }
}
