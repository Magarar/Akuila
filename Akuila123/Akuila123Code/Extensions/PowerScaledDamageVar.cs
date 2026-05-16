// PowerScaledDamageVar - 按能力牌打出数量缩放伤害的自定义 DamageVar
// 用于"每打出一张能力牌，伤害增加X"的卡牌效果。
// 替换普通的 DamageVar 使用，{Damage:diff()} 会自动显示含能力牌加成后的总伤害。
//
// 使用方式：
// 在卡牌的 CanonicalVars 中使用 PowerScaledDamageVar 替换 DamageVar：
//   new PowerScaledDamageVar(baseDamage, ValueProp.Move)
//
// 同时需要提供一个 "PowerBonus" DynamicVar 表示每张能力牌增加多少伤害：
//   new DynamicVar("PowerBonus", 4m)

using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace Akuila123.Akuila123Code.Extensions;

/// <summary>
/// 自定义伤害变量，预览时自动加上能力牌数量 × 每张能力牌伤害加成。
/// 替换普通的 DamageVar 使用，{Damage:diff()} 会实时显示包含能力牌加成的总伤害。
/// 不修改 BaseValue，仅影响 PreviewValue，因此不会永久改变卡牌状态。
/// </summary>
public class PowerScaledDamageVar : DamageVar
{
    public PowerScaledDamageVar(decimal damage, ValueProp props)
        : base("Damage", damage, props)
    {
    }

    public override void UpdateCardPreview(
        CardModel card, CardPreviewMode previewMode,
        Creature? target, bool runGlobalHooks)
    {
        // 先执行 DamageVar 原有的预览逻辑（附魔加成、力量/敏捷全局 Hook 等）
        base.UpdateCardPreview(card, previewMode, target, runGlobalHooks);

        // 在预览值上追加能力牌数量 × 每张能力牌加成
        var powerCount = PowerTracker.GetPlayedPowerCount();
        var powerBonus = card.DynamicVars["PowerBonus"].BaseValue;
        PreviewValue += powerCount * powerBonus;
    }
}
