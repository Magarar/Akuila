using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Akuila123.Akuila123Code.CardPools;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Random;
using PersonalMod.Debu999PersonalModCode.Extensions;
using PersonalMod.PersonalModCode.CardKeywords;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Akuila123.Akuila123Code.Cards;

/// <summary>
/// 崇高的憎恶 — 2费技能牌。
/// 随机移除一个谢幕曲能力。重复获得这个能力3次。
/// 升级：1费。
/// </summary>
[RegisterCard(typeof(AkuilaCardPool))]
public class GreatHate : ModCardTemplate
{
    public GreatHate()
        : base(2, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
    }

    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"res://Akuila123/images/card_portraits/{GetType().Name}.png"
    );
    
    protected override IEnumerable<string> RegisteredKeywordIds => [MyKeywords.CurtainCall];


    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        // 获取玩家身上所有谢幕曲能力（实现了 IRemovablePower）
        var curtainPowers = Owner.Creature.Powers
            .OfType<IRemovablePower>()
            .ToList();

        if (curtainPowers.Count == 0)
            return;

        // 随机选取一个
        var target = Rng.Chaotic.NextItem(curtainPowers);
        if (target is not ModPowerTemplate modPower)
            return;
        

        // 移除原能力
        await PowerCmd.Remove(modPower);

        // 从 Canonical 模板创建可变副本，施加 3 次
        for (var i = 0; i < 3; i++)
        {
            var mutable = modPower.MutableClone() as PowerModel;
            await PowerCmd.Apply(choiceContext, mutable, Owner.Creature, modPower.Amount, Owner.Creature, this, false);
        }
        
       
       
    }

    protected override void OnUpgrade()
    {
        EnergyCost.SetCustomBaseCost(1); // 2 → 1
    }
}
