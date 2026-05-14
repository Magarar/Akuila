using Godot;
using MegaCrit.Sts2.Core.Models.Cards;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;
using STS2RitsuLib.Utils;

namespace Akuila123.Akuila123Code.CardPools;

/// <summary>
/// 阿库莉亚的卡牌池
/// </summary>
public class AkuilaCardPool  : TypeListCardPoolModel
{
    // 卡池的ID。必须唯一防撞车。
    public override string Title => "Akuila123";
    public override string EnergyColorName => "Akuila123";

    // 描述中使用的能量图标。大小为24x24。
    public override string? TextEnergyIconPath => "res://Akuila123/images/energy_icon.png";
    // tooltip和卡牌左上角的能量图标。大小为74x74。
    public override string? BigEnergyIconPath => "res://Akuila123/images/energy_icon.png";

    // 卡池的主题色。
    public override Color DeckEntryCardColor => Color.Color8(127,135,210);
    // 能量表盘文字轮廓颜色
    public override Color EnergyOutlineColor => Color.Color8(127,135,210);
    // 如果你想用原版卡框换色，加这两行
    private static readonly Material? _poolFrameMaterial = MaterialUtils.CreateRgbShaderMaterial(0.498f, 0.529f, 0.824f);
    public override Material? PoolFrameMaterial => _poolFrameMaterial;

    // 卡池是否是无色。例如事件、状态等卡池就是无色的。
    public override bool IsColorless => false;
}
