using System.Linq;
using System.Threading.Tasks;
using Akuila123.Akuila123Code.Cards;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.ValueProps;
using PersonalMod.Debu999PersonalModCode.Extensions;
using PersonalMod.Debu999PersonalModCode.Powers;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Akuila123.Akuila123Code.Powers;

/// <summary>
/// 救赎的圣典 — 吟唱+谢幕曲能力。
/// 归零移除时获得格挡，对所有敌人造成伤害，生成救赎的圣殿加入手牌。
/// </summary>
[RegisterPower]
public class TemplePower : ChantPower, IRemovablePower
{
    private bool _upgraded;
    private decimal _blockAmount = 10m;
    private decimal _damageAmount = 10m;

    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override PowerInstanceType InstanceType => PowerInstanceType.Instanced;

    public override PowerAssetProfile AssetProfile => new(
        IconPath: $"res://Akuila123/images/powers/{GetType().Name}.png",
        BigIconPath: $"res://Akuila123/images/powers/big/{GetType().Name}.png"
    );

    public void SetValues(decimal block, decimal damage, bool upgraded)
    {
        AssertMutable();
        _blockAmount = block;
        _damageAmount = damage;
        _upgraded = upgraded;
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

        // 1. 获得格挡
        _ = await CreatureCmd.GainBlock(Owner, _blockAmount, ValueProp.Unpowered, null);

        // 2. 对所有敌人造成伤害
        var aliveEnemies = combatState.Enemies?
            .Where(e => e.IsAlive)
            .ToList();

        if (aliveEnemies != null && aliveEnemies.Count > 0)
        {
            _ = await CreatureCmd.Damage(
                ctx,
                aliveEnemies,
                _damageAmount,
                ValueProp.Unpowered,
                Owner
            );
        }

        // 3. 将救赎的圣殿加入手牌
        var token = combatState.CreateCard<Temple>(player);
        if (_upgraded)
        {
            token.UpgradeInternal();
            token.FinalizeUpgradeInternal();
        }

        await CardPileCmd.AddGeneratedCardToCombat(token, PileType.Hand, player);
    }
}
