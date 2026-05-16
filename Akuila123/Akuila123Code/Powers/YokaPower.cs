using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.ValueProps;
using PersonalMod.Debu999PersonalModCode.Extensions;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Akuila123.Akuila123Code.Powers;

/// <summary>
/// 打出能力牌时获得 [Amount] 点格挡。
/// </summary>
[RegisterPower]
public class YokaPower : ModPowerTemplate
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override PowerInstanceType InstanceType => PowerInstanceType.None;

    public override PowerAssetProfile AssetProfile => new(
        IconPath: $"res://Akuila123/images/powers/{GetType().Name}.png",
        BigIconPath: $"res://Akuila123/images/powers/big/{GetType().Name}.png"
    );

    /// <summary>
    /// 打出能力牌时获得 Amount 点格挡。
    /// </summary>
    public override async Task BeforeCardPlayed(CardPlay cardPlay)
    {
        // 只响应自己打出的牌
        if (cardPlay.Card.Owner.Creature != Owner)
            return;
        // 只响应能力牌
        if (cardPlay.Card.Type == CardType.Power || cardPlay.Card is ICrystallizeCard { IsCrystallizeMode: true })
        {
            _ = await CreatureCmd.GainBlock(
                Owner,
                (decimal)Amount,
                ValueProp.Unpowered,
                cardPlay,
                fast: false
            );
        }
        
       
    }
}
