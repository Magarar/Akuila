using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Akuila123.Akuila123Code.CardPools;
using Akuila123.Akuila123Code.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Akuila123.Akuila123Code.Cards;

/// <summary>
/// 彩虹冰饮 — 1费技能牌，消耗。
/// 移除你所有的Buff，在回合结束时重新获得这些buff。
/// 升级：移除消耗。
/// </summary>
[RegisterCard(typeof(AkuilaCardPool))]
public class IceDrink : ModCardTemplate
{
    public IceDrink()
        : base(1, CardType.Skill, CardRarity.Rare, TargetType.Self)
    {
    }

    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"res://Akuila123/images/card_portraits/{GetType().Name}.png"
    );

    /// <summary>
    /// 打出后消耗。
    /// </summary>
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 获取所有 Buff 能力
        var buffs = Owner.Creature.Powers
            .ToList();

        if (buffs.Count == 0)
            return;

        // 存储所有 Buff 的克隆和计数，然后移除
        var storedBuffs = new List<(PowerModel Clone, decimal Amount)>();
        foreach (var buff in buffs)
        {
            var amount = buff.Amount;
            var clone = buff.MutableClone() as PowerModel;
            if (clone == null) continue;

            storedBuffs.Add((clone, amount));

            if (buff is ModPowerTemplate modPower)
                await PowerCmd.Remove(modPower);
            else
                buff.SetAmount(0);
        }

        // 将存储的数据传给 IceDrinkPower
        IceDrinkPower.StorePendingBuffs(storedBuffs);

        // 施加 IceDrinkPower，用于在回合结束时恢复这些 buff
        _ = await PowerCmd.Apply<IceDrinkPower>(
            choiceContext,
            Owner.Creature,
            1,
            Owner.Creature,
            this
        );
    }

    protected override void OnUpgrade()
    {
        CardCmd.RemoveKeyword(this, CardKeyword.Exhaust);
    }
}
