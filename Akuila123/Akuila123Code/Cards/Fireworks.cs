using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Akuila123.Akuila123Code.CardPools;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Random;
using PersonalMod.Debu999PersonalModCode.Extensions;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Akuila123.Akuila123Code.Cards;

/// <summary>
/// 盛大花火 — 1费技能牌。
/// 随机移除一个谢幕曲能力。
/// 升级：移除所有谢幕曲能力。
/// </summary>
[RegisterCard(typeof(AkuilaCardPool))]
public class Fireworks : ModCardTemplate
{
    public Fireworks()
        : base(1, CardType.Skill, CardRarity.Common, TargetType.Self)
    {
    }

    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"res://Akuila123/images/card_portraits/{GetType().Name}.png"
    );

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 获取玩家身上所有实现了 IRemovablePower 的能力（谢幕曲）
        var curtainPowers = Owner.Creature.Powers
            .OfType<IRemovablePower>()
            .ToList();

        if (curtainPowers.Count == 0)
            return;

        if (CurrentUpgradeLevel > 0)
        {
            // 升级：移除所有谢幕曲能力
            foreach (var power in curtainPowers)
            {
                if (power is ModPowerTemplate modPower)
                    await PowerCmd.Remove(modPower);

            }
        }
        else
        {
            // 基础：随机移除一个
            var target = Rng.Chaotic.NextItem(curtainPowers);
            if (target is ModPowerTemplate modPower)
                await PowerCmd.Remove(modPower);

        }
    }

    protected override void OnUpgrade()
    {
        // 逻辑在 OnPlay 中由 CurrentUpgradeLevel 控制
    }
}
