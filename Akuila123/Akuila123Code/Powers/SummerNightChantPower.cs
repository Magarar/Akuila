using System.Linq;
using System.Threading.Tasks;
using Akuila123.Akuila123Code.Cards;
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
/// 真夏夜夜 — 吟唱+谢幕曲能力。
/// Amount=3，归零移除时生成一张免费真夏夜夜Token加入手牌。
/// </summary>
[RegisterPower]
public class SummerNightChantPower : ChantPower, IRemovablePower
{
    private bool _triggered;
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

    /// <summary>
    /// 吟唱期间无回合效果。
    /// </summary>
    public override Task OnChantTrigger(PlayerChoiceContext choiceContext)
        => Task.CompletedTask;

    /// <summary>
    /// 能力被移除时，生成一张没有结晶效果的真夏夜夜Token加入手牌。
    /// </summary>
    protected async Task OnRemoved()
    {
        if (_triggered)
            return;
        _triggered = true;

        if (Owner == null)
            return;

        var combatState = Owner.CombatState;
        if (combatState == null)
            return;

        var player = combatState.Players?.FirstOrDefault();
        if (player == null)
            return;

        var token = combatState.CreateCard<SummerNightToken>(player);
        if (_upgraded)
        {
            token.UpgradeInternal();
            token.FinalizeUpgradeInternal();
        }
        token.SetToFreeThisCombat();

        await CardPileCmd.AddGeneratedCardToCombat(token, PileType.Hand, player);
    }
}
