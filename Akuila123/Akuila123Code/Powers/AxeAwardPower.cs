using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Models;
using PersonalMod.Debu999PersonalModCode.Extensions;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Akuila123.Akuila123Code.Powers;

/// <summary>
/// 天斧授予 — 所有在战斗中临时增加的牌将被升级。
/// </summary>
[RegisterPower]
public class AxeAwardPower : ModPowerTemplate
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    public override PowerInstanceType InstanceType => PowerInstanceType.None;

    public override PowerAssetProfile AssetProfile => new(
        IconPath: $"res://Akuila123/images/powers/{GetType().Name}.png",
        BigIconPath: $"res://Akuila123/images/powers/big/{GetType().Name}.png"
    );

    /// <summary>
    /// 每当有卡被临时生成到战斗中时立即升级。
    /// </summary>
    public override async Task AfterCardGeneratedForCombat(CardModel card, Player? creator)
    {
        if (card.IsUpgradable)
        {
            card.UpgradeInternal();
            card.FinalizeUpgradeInternal();
        }
    }
}
