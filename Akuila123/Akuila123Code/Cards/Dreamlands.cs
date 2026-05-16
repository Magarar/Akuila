using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Akuila123.Akuila123Code.CardPools;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Powers;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Akuila123.Akuila123Code.Cards;

/// <summary>
/// 幻梦境 — 1费技能牌。
/// 移除你所有的Buff，每移除一个，获得1力量，1敏捷。消耗。
/// 升级：获得2力，2敏。
/// </summary>
[RegisterCard(typeof(AkuilaCardPool))]
public class Dreamlands : ModCardTemplate
{
    public Dreamlands()
        : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
    }

    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"res://Akuila123/images/card_portraits/{GetType().Name}.png"
    );

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("BuffAmount", 1m),
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var buffAmount = (int)DynamicVars["BuffAmount"].BaseValue;

        // 获取所有 Buff 能力
        var buffs = Owner.Creature.Powers
            .Where(p => p.Type == PowerType.Buff)
            .ToList();

        var count = 0;
        foreach (var buff in buffs)
        {
            if (buff is ModPowerTemplate modPower)
            {
                await PowerCmd.Remove(modPower);
                count++;
            }
            else
            {
                buff.SetAmount(0);
                count++;
            }
        }

        if (count <= 0)
            return;

        // 每移除一个 Buff，获得 buffAmount 点力量和敏捷
        _ = await PowerCmd.Apply<StrengthPower>(
            choiceContext, Owner.Creature, count * buffAmount, Owner.Creature, this
        );
        _ = await PowerCmd.Apply<DexterityPower>(
            choiceContext, Owner.Creature, count * buffAmount, Owner.Creature, this
        );
    }

    protected override void OnUpgrade()
    {
        DynamicVars["BuffAmount"].UpgradeValueBy(1); // 1 → 2
    }
}
