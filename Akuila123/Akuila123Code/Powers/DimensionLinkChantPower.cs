using System.Linq;
using System.Threading.Tasks;
using Akuila123.Akuila123Code.Cards;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using PersonalMod.Debu999PersonalModCode.Powers;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Akuila123.Akuila123Code.Powers;

/// <summary>
/// 次元链接 — 吟唱能力。触发时将一张次元链接加入手牌。
/// </summary>
[RegisterPower]
public class DimensionLinkChantPower : ChantPower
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

        var link = combatState.CreateCard<DimensionLink>(player);
        if (_upgraded)
        {
            link.UpgradeInternal();
            link.FinalizeUpgradeInternal();
        }

        await CardPileCmd.AddGeneratedCardToCombat(link, PileType.Hand, player);
    }
}
