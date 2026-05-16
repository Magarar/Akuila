using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Random;
using MegaCrit.Sts2.Core.ValueProps;
using PersonalMod.Debu999PersonalModCode.Powers;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Akuila123.Akuila123Code.Powers;

/// <summary>
/// 命运之轮 — 吟唱能力。触发时随机发动一个效果。
/// </summary>
[RegisterPower]
public class WheelOfFortunePower : ChantPower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override PowerInstanceType InstanceType => PowerInstanceType.Instanced;

    public override PowerAssetProfile AssetProfile => new(
        IconPath: $"res://Akuila123/images/powers/{GetType().Name}.png",
        BigIconPath: $"res://Akuila123/images/powers/big/{GetType().Name}.png"
    );

    public override async Task OnChantTrigger(PlayerChoiceContext choiceContext)
    {
        if (Owner == null)
            return;

        var roll = Rng.Chaotic.NextInt(0, 4);

        switch (roll)
        {
            case 0: // 回复4点生命
                await CreatureCmd.Heal(Owner, 4m);
                break;

            case 1: // 获得13点格挡
                _ = await CreatureCmd.GainBlock(Owner, 13m, ValueProp.Unpowered, null);
                break;

            case 2: // 获得3点力量
                _ = await PowerCmd.Apply<StrengthPower>(choiceContext, Owner, 3, Owner, null);
                break;

            case 3: // 获得30金币
                if (Owner.Player != null)
                    Owner.Player.Gold += 30;
                break;
        }
    }
}
