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
/// 龙之启示 — 谢幕曲能力。
/// 吟唱归零时获得永久最大能量提升。
/// </summary>
[RegisterPower]
public class RevelationPower : ChantPower,IRemovablePower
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
        new EnergyVar(1)
    ];

    public void SetEnergyAmount(int amount)
    {
        AssertMutable();
        DynamicVars.Energy.BaseValue = amount;
    }

    /// <summary>
    /// 吟唱归零时触发：施加 PyrePower 提升最大能量。
    /// </summary>
    public override async Task OnChantTrigger(PlayerChoiceContext choiceContext)
    {
        await Task.CompletedTask;
    }

    public async Task OnRemoved()
    {
        if (Owner == null)
            return;
        
        var choiceContext = new ThrowingPlayerChoiceContext();

        _ = await PowerCmd.Apply<PyrePower>(
            choiceContext,
            Owner,
            DynamicVars.Energy.BaseValue,
            Owner,
            null,
            false
        );
    }
}
