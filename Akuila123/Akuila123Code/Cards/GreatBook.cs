using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Akuila123.Akuila123Code.CardPools;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Random;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Akuila123.Akuila123Code.Cards;

/// <summary>
/// 崇高的天书 — 1费技能牌。
/// 随机复制一个已有的能力。消耗。
/// 升级：移除消耗。
/// </summary>
[RegisterCard(typeof(AkuilaCardPool))]
public class GreatBook : ModCardTemplate
{
    public GreatBook()
        : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
    }

    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"res://Akuila123/images/card_portraits/{GetType().Name}.png"
    );

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 获取所有 Buff 能力
        var buffs = Owner.Creature.Powers
            .Where(p => p.Type == PowerType.Buff)
            .ToList();

        if (buffs.Count == 0)
            return;

        // 随机选取一个
        var source = Rng.Chaotic.NextItem(buffs);
         var amount = source.Amount;

        // 通过 ModelDb 获取 Canonical 实例，创建可变副本后重新施加
    //    var canonical = ModelDb.GetById<PowerModel>(source.Id);
        var mutable = source.MutableClone() as PowerModel;
        await PowerCmd.Apply(choiceContext, mutable, Owner.Creature, amount, Owner.Creature, this, false);
    }

    protected override void OnUpgrade()
    {
        CardCmd.RemoveKeyword(this, CardKeyword.Exhaust);
    }
}
