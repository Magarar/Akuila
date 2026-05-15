using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.ValueProps;
using PersonalMod.Debu999PersonalModCode.Extensions;
using PersonalMod.Debu999PersonalModCode.Powers;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Akuila123.Akuila123Code.Powers;

/// <summary>
/// 相誓无违 — 谢幕曲能力。
/// Amount=1，移除时为玩家获得格挡。
/// </summary>
[RegisterPower]
public class SwearingPower : ModPowerTemplate, IRemovablePower
{
    private bool _triggered;
    private decimal _blockAmount = 16m;

    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    public override PowerInstanceType InstanceType => PowerInstanceType.Instanced;

    public override PowerAssetProfile AssetProfile => new(
        IconPath: $"res://Akuila123/images/powers/{GetType().Name}.png",
        BigIconPath: $"res://Akuila123/images/powers/big/{GetType().Name}.png"
    );

    public void SetBlockAmount(decimal amount)
    {
        AssertMutable();
        _blockAmount = amount;
    }
    
    Task IRemovablePower.OnRemoved() => OnRemoved();

    protected async Task OnRemoved()
    {
        if (_triggered)
            return;
        _triggered = true;

        PlayerChoiceContext ctx = new ThrowingPlayerChoiceContext();
        if (ctx == null || Owner == null)
            return;

        _ = await CreatureCmd.GainBlock(Owner, _blockAmount, ValueProp.Unpowered, null);
    }
}
