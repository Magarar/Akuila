using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Powers;
using PersonalMod.Debu999PersonalModCode.Powers;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Akuila123.Akuila123Code.Powers;

/// <summary>
/// 镜花水月 — 吟唱计数归零前，每回合触发时获得一层缓冲。
/// </summary>
[RegisterPower]
public class MiragePower : ChantPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override PowerInstanceType InstanceType => PowerInstanceType.Instanced;

    public override PowerAssetProfile AssetProfile => new(
        IconPath: $"res://Akuila123/images/powers/{GetType().Name}.png",
        BigIconPath: $"res://Akuila123/images/powers/big/{GetType().Name}.png"
    );

    /// <summary>
    /// 每次吟唱触发时，获得一层缓冲。
    /// </summary>
    public override async Task OnChantTrigger(PlayerChoiceContext choiceContext)
    {
        _ = await PowerCmd.Apply<BufferPower>(
            choiceContext,
            Owner,
            1,
            Owner,
            null,
            false
        );
    }
}
