using System.Linq;
using System.Threading.Tasks;
using Akuila123.Akuila123Code.CardPools;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Akuila123.Akuila123Code.Cards;

/// <summary>
/// 铁斩波Extra — X费攻击牌。
/// 造成X次5点伤害，获得X次5点格挡。
/// 升级：7伤，7格挡。
/// </summary>
[RegisterCard(typeof(AkuilaCardPool))]
public class SuperIronWave : ModCardTemplate
{
    public SuperIronWave()
        : base(0, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy, true)
    {
    }

    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"res://Akuila123/images/card_portraits/{GetType().Name}.png"
    );

    protected override bool HasEnergyCostX => true;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(5m, ValueProp.Move),
        new BlockVar(5m, ValueProp.Unpowered),
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, nameof(cardPlay.Target));

        var xValue = this.ResolveEnergyXValue();
        if (xValue <= 0)
            return;

        var damage = (int)DynamicVars.Damage.BaseValue;
        var block = (int)DynamicVars.Block.BaseValue;

        // 造成 X 次伤害
        for (var i = 0; i < xValue; i++)
        {
            _ = await DamageCmd.Attack(damage)
                .FromCard(this)
                .Targeting(cardPlay.Target)
                .WithHitFx("vfx/vfx_attack_blunt", tmpSfx: "blunt_attack.mp3")
                .Execute(choiceContext);
        }

        // 获得 X 次格挡
        for (var i = 0; i < xValue; i++)
        {
            _ = await CreatureCmd.GainBlock(
                Owner.Creature,
                block,
                ValueProp.Unpowered,
                cardPlay
            );
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(2); // 5 → 7
        DynamicVars.Block.UpgradeValueBy(2);  // 5 → 7
    }
}
