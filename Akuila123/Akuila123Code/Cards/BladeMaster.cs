using System.Threading.Tasks;
using Akuila123.Akuila123Code.CardPools;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Akuila123.Akuila123Code.Cards;

/// <summary>
/// 真空剑圣 — 1费攻击牌，稀有。
/// 造成18点伤害，用罗生门填满你的手牌。
/// 升级：造成22点伤害。
/// </summary>
[RegisterCard(typeof(AkuilaCardPool))]
public class BladeMaster : ModCardTemplate
{
    private const int MaxHandSize = 10;

    public BladeMaster()
        : base(1, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy)
    {
    }

    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"res://Akuila123/images/card_portraits/{GetType().Name}.png"
    );

    protected override HashSet<CardTag> CanonicalTags => [CardTag.Strike];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(18m, ValueProp.Move),
    ];

    protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
        [HoverTipFactory.FromCard<RashomonGate>()];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, nameof(cardPlay.Target));

        // 1. 造成伤害
        _ = await DamageCmd.Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this)
            .Targeting(cardPlay.Target)
            .WithHitFx("vfx/vfx_attack_blunt", tmpSfx: "blunt_attack.mp3")
            .Execute(choiceContext);

        // 2. 用罗生门填满手牌
        var player = Owner;
        var combatState = this.CombatState;
        if (combatState == null)
            return;

        var handPile = PileType.Hand.GetPile(player);
        var currentHandSize = handPile?.Cards.Count ?? 0;
        var fillCount = MaxHandSize - currentHandSize;

        if (fillCount <= 0)
            return;

        var upgraded = IsUpgraded;
        for (var i = 0; i < fillCount; i++)
        {
            var gate = combatState.CreateCard<RashomonGate>(player);
            if (upgraded)
            {
                gate.UpgradeInternal();
                gate.FinalizeUpgradeInternal();
            }
            await CardPileCmd.AddGeneratedCardToCombat(gate, PileType.Hand, player);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(4); // 18 → 22
    }
}
