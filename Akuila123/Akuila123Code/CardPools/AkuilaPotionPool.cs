using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Akuila123.Akuila123Code.CardPools;

/// <summary>
/// 阿库莉亚的药水池
/// </summary>
public class AkuilaPotionPool : TypeListPotionPoolModel
{
    public override string EnergyColorName => "Akuila123";

    // 描述中使用的能量图标。大小为24x24。
    public override string? TextEnergyIconPath => "res://Akuila123/images/energy_icon.png";
    // tooltip和卡牌左上角的能量图标。大小为74x74。
    public override string? BigEnergyIconPath => "res://Akuila123/images/energy_icon.png";
}
