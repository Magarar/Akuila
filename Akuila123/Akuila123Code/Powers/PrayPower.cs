using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using PersonalMod.Debu999PersonalModCode.Extensions;
using PersonalMod.Debu999PersonalModCode.Powers;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Akuila123.Akuila123Code.Powers;

/// <summary>
/// 祈心永祝 — 吟唱+谢幕曲能力。
/// 归零移除时获得 Intangible。
/// </summary>
[RegisterPower]
public class PrayPower : ChantPower, IRemovablePower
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
        new DynamicVar("Count", 6m),
    ];

    public void SetIntangibleAmount(int amount)
    {
        AssertMutable();
        DynamicVars["Count"].BaseValue = amount;
    }

    Task IRemovablePower.OnRemoved() => OnRemoved();

    public override Task OnChantTrigger(PlayerChoiceContext choiceContext)
        => Task.CompletedTask;

    protected async Task OnRemoved()
    {

        var ctx = new ThrowingPlayerChoiceContext();
        if (ctx == null || Owner == null)
            return;

        _ = await PowerCmd.Apply<IntangiblePower>(
            ctx, Owner, DynamicVars["Count"].BaseValue, Owner, null, false
        );
    }
}
