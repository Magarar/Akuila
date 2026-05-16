using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using PersonalMod.Debu999PersonalModCode.Powers;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Akuila123.Akuila123Code.Powers;

/// <summary>
/// 操量 — 吟唱能力。
/// 每次触发时使牌组中所有攻击牌的伤害+3，技能牌的格挡+3。
/// </summary>
[RegisterPower]
public class ManipulatePower : ChantPower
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
        new DynamicVar("BuffAmount", 3m),
    ];

    public void SetBuffAmount(decimal amount)
    {
        AssertMutable();
        DynamicVars["BuffAmount"].BaseValue = amount;
    }

    public override async Task OnChantTrigger(PlayerChoiceContext choiceContext)
    {
        if (Owner == null)
            return;

        var buffAmount = (int)DynamicVars["BuffAmount"].BaseValue;

        // 收集所有牌堆中的卡牌（手牌、抽牌堆、弃牌堆）
        var pileTypes = new[] { PileType.Hand, PileType.Draw, PileType.Discard };
        var allCards = pileTypes
            .Select(p => p.GetPile(Owner.Player))
            .Where(pile => pile != null)
            .SelectMany(pile => pile.Cards)
            .ToList();

        foreach (var card in allCards)
        {
            if (card.DynamicVars.TryGetValue("Damage", out var damageVar))
                damageVar.BaseValue += buffAmount;
            if (card.DynamicVars.TryGetValue("Block", out var blockVar))
                blockVar.BaseValue += buffAmount;
        }

        await Task.CompletedTask;
    }
}
