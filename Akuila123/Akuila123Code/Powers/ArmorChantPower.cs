using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using PersonalMod.Debu999PersonalModCode.Powers;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Akuila123.Akuila123Code.Powers;

/// <summary>
/// 遁甲天书 — 吟唱能力。触发时获得覆甲。
/// </summary>
[RegisterPower]
public class ArmorChantPower : ChantPower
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
        new DynamicVar("PlatingAmount", 9m),
    ];

    public void SetPlatingAmount(int amount)
    {
        DynamicVars["PlatingAmount"].BaseValue = amount;
    }

    /// <summary>
    /// 吟唱归零时触发：获得覆甲。
    /// </summary>
    public override async Task OnChantTrigger(PlayerChoiceContext choiceContext)
    {
        if (Owner == null)
            return;

        _ = await PowerCmd.Apply<PlatingPower>(
            choiceContext,
            Owner,
            DynamicVars["PlatingAmount"].BaseValue,
            Owner,
            null,
            false
        );
    }
}
