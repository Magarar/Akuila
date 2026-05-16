using System.Linq;
using System.Threading.Tasks;
using Akuila123.Akuila123Code.Cards;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using PersonalMod.Debu999PersonalModCode.Extensions;
using PersonalMod.Debu999PersonalModCode.Powers;
using STS2RitsuLib.Combat.Powers;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Akuila123.Akuila123Code.Powers;

/// <summary>
/// 恶意扩大 — 谢幕曲能力。
/// 归零移除时将一张忧虑缩小加入手牌。
/// </summary>
[RegisterPower]
public class LargeCurtainPower : ModPowerTemplate, IRemovablePower
{
    private bool _upgraded;

    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override PowerInstanceType InstanceType => PowerInstanceType.Instanced;

    public override PowerAssetProfile AssetProfile => new(
        IconPath: $"res://Akuila123/images/powers/{GetType().Name}.png",
        BigIconPath: $"res://Akuila123/images/powers/big/{GetType().Name}.png"
    );

    public void SetUpgraded(bool upgraded) => _upgraded = upgraded;

    Task IRemovablePower.OnRemoved() => OnRemoved();

    protected async Task OnRemoved()
    {

        var ctx = new ThrowingPlayerChoiceContext();
        if (ctx == null || Owner == null)
            return;

        var combatState = Owner.CombatState;
        if (combatState == null)
            return;

        var player = combatState.Players?.FirstOrDefault();
        if (player == null)
            return;

        // 将一张忧虑缩小加入手牌
        var token = combatState.CreateCard<Shrink>(player);
        if (_upgraded)
        {
            token.UpgradeInternal();
            token.FinalizeUpgradeInternal();
        }
        token.SetToFreeThisCombat();

        await CardPileCmd.AddGeneratedCardToCombat(token, PileType.Hand, player);
    }
}
