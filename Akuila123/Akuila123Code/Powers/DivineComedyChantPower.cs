using System.Linq;
using System.Threading.Tasks;
using Akuila123.Akuila123Code.Cards;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Random;
using PersonalMod.Debu999PersonalModCode.Powers;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Akuila123.Akuila123Code.Powers;

/// <summary>
/// 神曲 — 吟唱能力。
/// 每次触发时打出一张免费的神曲。
/// </summary>
[RegisterPower]
public class DivineComedyChantPower : ChantPower
{
    private bool _upgraded;

    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override PowerInstanceType InstanceType => PowerInstanceType.Instanced;

    public override PowerAssetProfile AssetProfile => new(
        IconPath: $"res://Akuila123/images/powers/{GetType().Name}.png",
        BigIconPath: $"res://Akuila123/images/powers/big/{GetType().Name}.png"
    );

    public void SetUpgraded(bool upgraded) => _upgraded = upgraded;

    public override async Task OnChantTrigger(PlayerChoiceContext choiceContext)
    {
        if (Owner == null)
            return;

        var combatState = Owner.CombatState;
        if (combatState == null)
            return;

        var player = combatState.Players?.FirstOrDefault();
        if (player == null)
            return;

        var aliveEnemies = combatState.Enemies?
            .Where(e => e.IsAlive)
            .ToList();
        if (aliveEnemies == null || aliveEnemies.Count == 0)
            return;

        // 随机选一个敌方目标
        var target = Rng.Chaotic.NextItem(aliveEnemies);

        // 创建神曲并自动打出
        var token = combatState.CreateCard<DivineComedy>(player);
        if (_upgraded)
        {
            token.UpgradeInternal();
            token.FinalizeUpgradeInternal();
        }
        token.SetToFreeThisCombat();

        await CardCmd.AutoPlay(choiceContext, token, target);
    }
}
