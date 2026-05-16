using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using PersonalMod.Debu999PersonalModCode.Extensions;
using PersonalMod.Debu999PersonalModCode.Powers;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Akuila123.Akuila123Code.Powers;

/// <summary>
/// 祥和的教会 — 吟唱+谢幕曲能力。
/// 归零移除时抽牌。
/// </summary>
[RegisterPower]
public class ChurchPower : ChantPower, IRemovablePower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override PowerInstanceType InstanceType => PowerInstanceType.Instanced;

    public override PowerAssetProfile AssetProfile => new(
        IconPath: $"res://Akuila123/images/powers/{GetType().Name}.png",
        BigIconPath: $"res://Akuila123/images/powers/big/{GetType().Name}.png"
    );

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new CardsVar(3)
    ];

    public void SetDrawCount(int amount)
    {
        AssertMutable();
        DynamicVars.Cards.BaseValue = amount;
    }

    Task IRemovablePower.OnRemoved() => OnRemoved();

    public override Task OnChantTrigger(PlayerChoiceContext choiceContext)
        => Task.CompletedTask;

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

        _ = await CardPileCmd.Draw(ctx, DynamicVars.Cards.BaseValue, player);
    }
}
