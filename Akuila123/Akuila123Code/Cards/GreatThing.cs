using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Akuila123.Akuila123Code.CardPools;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Cards;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Akuila123.Akuila123Code.Cards;

/// <summary>
/// 停滞伟大之物 — 1费技能牌。
/// 获得3点能量，移除左数第一个Buff。消耗。
/// 升级：移除消耗。
/// </summary>
[RegisterCard(typeof(AkuilaCardPool))]
public class GreatThing : ModCardTemplate
{
    public GreatThing()
        : base(1, CardType.Skill, CardRarity.Common, TargetType.Self)
    {
    }

    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"res://Akuila123/images/card_portraits/{GetType().Name}.png"
    );

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new EnergyVar(3)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 1. 获得能量
        var energyAmount = (int)DynamicVars.Energy.BaseValue;
        await PlayerCmd.GainEnergy(energyAmount,Owner);

        // 2. 移除左数第一个Buff
        var firstBuff = Owner.Creature.Powers
            .FirstOrDefault(p => p.Type == PowerType.Buff);

        if (firstBuff != null)
        {
            if (firstBuff is ModPowerTemplate modPower)
            {
                await PowerCmd.Remove(modPower);
            }
            else
            {
                firstBuff.SetAmount(0);
            }
        }
    }

    protected override void OnUpgrade()
    {
        // 移除消耗关键字
        CardCmd.RemoveKeyword(this, CardKeyword.Exhaust);
    }
}
