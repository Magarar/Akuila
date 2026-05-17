using Akuila123.Akuila123Code.Epochs;
using Godot;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Entities.Characters;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Characters;
using STS2RitsuLib.Scaffolding.Content;
using STS2RitsuLib.Scaffolding.Godot;

namespace Akuila123.Akuila123Code.Characters;

/// <summary>
/// 阿库莉亚 (Akuila) — 自定义可玩角色
/// 颜色: #7f87d2 (RGB: 127, 135, 210) 淡紫蓝
/// 
/// ★ 需要手动创建的资源 ★
/// 场景:
///   Akuila123/scenes/character/akuila_character.tscn     — 战斗视觉场景
///   Akuila123/scenes/ui/energy/akuila_energy_counter.tscn — 能量计数器
/// 图片:
///   Akuila123/images/ui/top_panel/akuila_character_icon.png — 顶部面板图标
///   Akuila123/images/map/akuila_map_marker.png              — 地图标记
/// 本地化:（已创建）
///   Akuila123/localization/eng/characters.json
///   Akuila123/localization/zhs/characters.json
/// 自定义卡牌边框材质（可选）:
///   scenes/materials/card_frame_akuila.tres （参考原版 card_frame_blue 等创建）
/// </summary>

[RegisterCharacter]
[UnlockEpochAfterRunAs(typeof(AkuilaEpochs.AkuilaCardEpoch))]
[UnlockEpochAfterWinAs(typeof(AkuilaEpochs.AkuilaVictoryEpoch))]
[UnlockEpochAfterEliteVictories(typeof(AkuilaEpochs.AkuilaEliteEpoch))]
[UnlockEpochAfterBossVictories(typeof(AkuilaEpochs.AkuilaBossEpoch))]
[UnlockEpochAfterAscensionOneWin(typeof(AkuilaEpochs.AkuilaAscensionOneEpoch))]
[RevealAscensionAfterEpoch(typeof(AkuilaEpochs.AkuilaVictoryEpoch))]
public class AkuilaCharacter : ModCharacterTemplate<
    CardPools.AkuilaCardPool,
    CardPools.AkuilaRelicPool,
    CardPools.AkuilaPotionPool>
{
    // ==================== 基础属性 ====================

    /// <summary>初始生命值</summary>
    public override int StartingHp => 70;

    /// <summary>初始金币</summary>
    public override int StartingGold => 99;

    /// <summary>最大能量（默认 3）</summary>
    public override int MaxEnergy => 3;

    /// <summary>角色性别 — 女性（阿库莉亚）</summary>
    public override CharacterGender Gender => CharacterGender.Feminine;

    // ==================== 视觉相关颜色 ====================
    /// <summary>名称颜色 — #7f87d2 淡紫蓝</summary>
    public override Color NameColor => Color.Color8(127, 135, 210);
    
    /// <summary>能量标签轮廓颜色</summary>
    public override Color EnergyLabelOutlineColor => Color.Color8(90, 97, 154);
    
    /// <summary>地图绘制颜色</summary>
    public override Color MapDrawingColor => Color.Color8(127, 135, 210);
    
    /// <summary>对话框颜色</summary>
    public override Color DialogueColor => Color.Color8(127, 135, 210);
    
    /// <summary>对话气泡颜色</summary>
    public override VfxColor SpeechBubbleColor => VfxColor.Blue;

    /// <summary>占位角色回退（资源缺失时使用铁甲战士的）</summary>
    public override string? PlaceholderCharacterId => "ironclad";

    // ==================== 资源配置 ====================

    /// <summary>
    /// 当前使用铁甲战士资源作为占位。
    /// 手动资源就绪后，取消注释下方的完整 AssetProfile 并注释此行。
    /// </summary>
    public override CharacterAssetProfile AssetProfile => CharacterAssetProfiles.Merge(
        CharacterAssetProfiles.Ironclad(),
        new(
            Scenes: new(
                // 人物模型tscn路径。
                VisualsPath: "res://Akuila123/scenes/character.tscn",
                // 能量表盘tscn路径。
                EnergyCounterPath: "res://Akuila123/scenes/energy_counter.tscn",
                // 商店人物场景。
                MerchantAnimPath: "res://Akuila123/scenes/character_merchant.tscn",
                // 篝火休息场景。
                RestSiteAnimPath: "res://Akuila123/scenes/character_rest_site.tscn"
            ),
            Ui: new(
                // 人物头像路径。
                IconTexturePath: "res://Akuila123/images/icon.svg",
                // 人物头像2号。
                IconPath: "res://Akuila123/scenes/icon.tscn",
                // 人物选择背景。
                CharacterSelectBgPath: "res://Akuila123/scenes/bg.tscn",
                // 人物选择图标。
                CharacterSelectIconPath: "res://Akuila123/images/char_select.png",
                // 人物选择图标-锁定状态。
                CharacterSelectLockedIconPath: "res://Akuila123/images/char_select_locked.png"
                // 人物选择过渡动画。
                // CharacterSelectTransitionPath: "res://materials/transitions/ironclad_transition_mat.tres",
                // 地图上的角色标记图标、表情轮盘上的角色头像
                // MapMarkerPath: null
            ),
            Vfx: new(
                // 卡牌拖尾场景。
                // TrailPath: "res://scenes/vfx/card_trail_ironclad.tscn"
            ),
            Audio: new(
                // 攻击音效
                // AttackSfx: null,
                // 施法音效
                // CastSfx: null,
                // 死亡音效
                // DeathSfx: null,
                // 角色选择音效
                // CharacterSelectSfx: null,
                // 过渡音效
                // CharacterTransitionSfx: "event:/sfx/ui/wipe_ironclad"
            ),
            Multiplayer: new(
                // 多人模式-手指。
                // ArmPointingTexturePath: null,
                // 多人模式剪刀石头布-石头。
                // ArmRockTexturePath: null,
                // 多人模式剪刀石头布-布。
                // ArmPaperTexturePath: null,
                // 多人模式剪刀石头布-剪刀。
                // ArmScissorsTexturePath: null
            )));
    
    // 攻击和施法动画延迟，以对齐动画
    public override float AttackAnimDelay => 0f;
    public override float CastAnimDelay => 0f;
    
    
    // 自动转换人物场景，让你不需要手动挂脚本。复制即可。
    protected override NCreatureVisuals? TryCreateCreatureVisuals() => RitsuGodotNodeFactories.CreateFromScenePath<NCreatureVisuals>(AssetProfile.Scenes!.VisualsPath!);
    
    // 攻击建筑师的攻击特效列表
    public override List<string> GetArchitectAttackVfx() => [
        "vfx/vfx_attack_blunt",
        "vfx/vfx_heavy_blunt",
        "vfx/vfx_attack_slash",
        "vfx/vfx_bloody_impact",
        "vfx/vfx_rock_shatter"
    ];
    
    
}
