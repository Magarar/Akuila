using Akuila123.Akuila123Code.CardPools;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using PersonalMod.Debu999PersonalModCode.Powers;
using PersonalMod.PersonalModCode.CardKeywords;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Akuila123.Akuila123Code.Cards;

[RegisterCard(typeof(AkuilaCardPool))]
public class Puppet: ModCardTemplate
{
    public Puppet()
        : base(1, CardType.Power, CardRarity.Uncommon, TargetType.Self)
    {
    }
    
    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"res://Akuila123/images/card_portraits/{GetType().Name}.png"
    );

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("PuppetBlock", 6m),
    ];
    
    protected override IEnumerable<string> RegisteredKeywordIds => [MyKeywords.Chant];

    //todo:要重写
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var block = DynamicVars["PuppetBlock"].BaseValue;

        //todo: 后续要改
        var power = await PowerCmd.Apply<PuppetPower>(
            choiceContext,
            Owner.Creature,
            block,
            Owner.Creature,
            this
        );
    }

    protected override void OnUpgrade()
    {
        CardCmd.ApplyKeyword(this, CardKeyword.Innate);
    }
}