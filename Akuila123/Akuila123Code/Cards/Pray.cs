using System.Collections.Generic;
using System.Threading.Tasks;
using Akuila123.Akuila123Code.CardPools;
using Akuila123.Akuila123Code.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Cards;
using PersonalMod.Debu999PersonalModCode.Powers;
using PersonalMod.PersonalModCode.CardKeywords;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Akuila123.Akuila123Code.Cards;

/// <summary>
/// 祈心永祝 — 2费能力牌。
/// 吟唱6。谢幕曲：获得1层无实体。
/// 升级：获得2层。
/// </summary>
[RegisterCard(typeof(AkuilaCardPool))]
public class Pray : ModCardTemplate
{
    public Pray()
        : base(2, CardType.Power, CardRarity.Uncommon, TargetType.Self)
    {
    }

    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"res://Akuila123/images/card_portraits/{GetType().Name}.png"
    );

    protected override IEnumerable<string> RegisteredKeywordIds => [MyKeywords.Chant, MyKeywords.CurtainCall];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("ChantCount", 6m),
        new DynamicVar("IntangibleAmount", 1m),
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var count = (int)DynamicVars["ChantCount"].BaseValue;
        var upgraded = IsUpgraded;

        var power = await PowerCmd.Apply<PrayPower>(
            choiceContext,
            Owner.Creature,
            count,
            Owner.Creature,
            this
        );
        power.SetIntangibleAmount(upgraded ? 2 : 1);
    }

    protected override void OnUpgrade()
    {
        DynamicVars["IntangibleAmount"].UpgradeValueBy(1); 
    }
}
