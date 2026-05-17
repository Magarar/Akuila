using Akuila123.Akuila123Code.Cards;
using Akuila123.Akuila123Code.CardPools;
using Akuila123.Akuila123Code.Characters;
using Akuila123.Akuila123Code.Relics;
using MegaCrit.Sts2.Core.Timeline;
using STS2RitsuLib.Content;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;
using STS2RitsuLib.Timeline.Scaffolding;

namespace Akuila123.Akuila123Code.Epochs;

public class AkuilaEpochs
{
    // ============ 故事 ============

    [RegisterStory]
    public class AkuilaStory : ModStoryTemplate
    {
        protected override string StoryKey => "Akuila";

        /// <summary>
        /// 生成通过第 actNum 幕的时期的键（actNum 从 0 开始）。
        /// </summary>
        internal static string ActEpochKey(int actNum) =>
            ModContentRegistry.GetFixedPublicEntry(MainFile.ModId, typeof(AkuilaCharacter)) + $"{actNum + 1}_EPOCH";
    }

    // ============ 角色基础纪元 ============

    /// <summary>
    /// 阿库莉亚角色解锁纪元。该时期会使用 AutoTimelineSlotBeforeColumn 自动分配时间线位置。
    /// 解锁后，AkuilaCardPool 中所有卡牌可用。
    /// </summary>
    [RegisterEpoch]
    [RegisterStoryEpoch(typeof(AkuilaStory), Order = 0)]
    [AutoTimelineSlotBeforeColumn(EpochEra.Seeds0)]
    public class AkuilaCharacterEpoch : CharacterUnlockEpochTemplate<AkuilaCharacter>
    {
        // 使用与 ProgressSaveManager 查找一致的格式：{character_entry}_EPOCH
        public override string Id =>
            ModContentRegistry.GetFixedPublicEntry(MainFile.ModId, typeof(AkuilaCharacter)) + "_EPOCH";

        public override EpochAssetProfile AssetProfile => new(
            PackedPortraitPath: "res://Akuila123/images/icon.svg",
            BigPortraitPath: "res://Akuila123/images/icon.svg"
        );

        protected override IEnumerable<Type> ExpansionEpochTypes =>
        [
            typeof(AkuilaCardEpoch),
            typeof(AkuilaAct1Epoch),
            typeof(AkuilaAct2Epoch),
            typeof(AkuilaAct3Epoch),
            typeof(AkuilaVictoryEpoch),
            typeof(AkuilaEliteEpoch),
            typeof(AkuilaBossEpoch),
            typeof(AkuilaAscensionOneEpoch),
        ];
    }

    // ============ 幕纪元 ============

    /// <summary>通过第一幕后解锁</summary>
    [RegisterEpoch]
    [RegisterStoryEpoch(typeof(AkuilaStory), Order = 1)]
    [AutoTimelineSlot(EpochEra.Blight1)]
    public class AkuilaAct1Epoch : ModEpochTemplate
    {
        public override string Id => AkuilaStory.ActEpochKey(1);

        public override EpochAssetProfile AssetProfile => new(
            PackedPortraitPath: "res://Akuila123/images/icon.svg",
            BigPortraitPath: "res://Akuila123/images/icon.svg"
        );
    }

    /// <summary>通过第二幕后解锁，释放 AkuilaRelicPool 所有遗物</summary>
    [RegisterEpoch]
    [RegisterStoryEpoch(typeof(AkuilaStory), Order = 2)]
    [AutoTimelineSlot(EpochEra.Peace0)]
    public class AkuilaAct2Epoch : ModEpochTemplate
    {
        public override string Id => AkuilaStory.ActEpochKey(2);

        public override EpochAssetProfile AssetProfile => new(
            PackedPortraitPath: "res://Akuila123/images/icon.svg",
            BigPortraitPath: "res://Akuila123/images/icon.svg"
        );
    }

    /// <summary>通过第三幕后解锁</summary>
    [RegisterEpoch]
    [RegisterStoryEpoch(typeof(AkuilaStory), Order = 3)]
    [AutoTimelineSlot(EpochEra.Seeds2)]
    public class AkuilaAct3Epoch : ModEpochTemplate
    {
        public override string Id => AkuilaStory.ActEpochKey(3);

        public override EpochAssetProfile AssetProfile => new(
            PackedPortraitPath: "res://Akuila123/images/icon.svg",
            BigPortraitPath: "res://Akuila123/images/icon.svg"
        );
    }

    /// <summary>最终胜利纪元</summary>
    [RegisterEpoch]
    [RegisterStoryEpoch(typeof(AkuilaStory), Order = 4)]
    [AutoTimelineSlot(EpochEra.Blight2)]
    public class AkuilaVictoryEpoch : ModEpochTemplate
    {
        public override string Id => "AKUILA_VICTORY_EPOCH";

        public override EpochAssetProfile AssetProfile => new(
            PackedPortraitPath: "res://Akuila123/images/icon.svg",
            BigPortraitPath: "res://Akuila123/images/icon.svg"
        );
    }

    // ============ 额外里程碑纪元 ============

    /// <summary>
    /// 卡牌解锁纪元。首次以阿库莉亚开始一局跑酷时解锁。
    /// </summary>
    [RegisterEpoch]
    [RegisterStoryEpoch(typeof(AkuilaStory), Order = 5)]
    [AutoTimelineSlot(EpochEra.Seeds0)]
    public class AkuilaCardEpoch : ModEpochTemplate
    {
        public override string Id => "AKUILA_CARD_EPOCH";

        public override EpochAssetProfile AssetProfile => new(
            PackedPortraitPath: "res://Akuila123/images/icon.svg",
            BigPortraitPath: "res://Akuila123/images/icon.svg"
        );
    }

    /// <summary>精英里程碑</summary>
    [RegisterEpoch]
    [RegisterStoryEpoch(typeof(AkuilaStory), Order = 6)]
    [AutoTimelineSlot(EpochEra.Prehistoria2)]
    public class AkuilaEliteEpoch : ModEpochTemplate
    {
        public override string Id => "AKUILA_ELITE_MILESTONE_EPOCH";

        public override EpochAssetProfile AssetProfile => new(
            PackedPortraitPath: "res://Akuila123/images/icon.svg",
            BigPortraitPath: "res://Akuila123/images/icon.svg"
        );
    }

    /// <summary>首领里程碑</summary>
    [RegisterEpoch]
    [RegisterStoryEpoch(typeof(AkuilaStory), Order = 7)]
    [AutoTimelineSlot(EpochEra.Flourish0)]
    public class AkuilaBossEpoch : ModEpochTemplate
    {
        public override string Id => "AKUILA_BOSS_MILESTONE_EPOCH";

        public override EpochAssetProfile AssetProfile => new(
            PackedPortraitPath: "res://Akuila123/images/icon.svg",
            BigPortraitPath: "res://Akuila123/images/icon.svg"
        );
    }

    /// <summary>进阶 1 里程碑</summary>
    [RegisterEpoch]
    [RegisterStoryEpoch(typeof(AkuilaStory), Order = 8)]
    [AutoTimelineSlot(EpochEra.Invitation5)]
    public class AkuilaAscensionOneEpoch : ModEpochTemplate
    {
        public override string Id => "AKUILA_ASCENSION_ONE_EPOCH";

        public override EpochAssetProfile AssetProfile => new(
            PackedPortraitPath: "res://Akuila123/images/icon.svg",
            BigPortraitPath: "res://Akuila123/images/icon.svg"
        );
    }
}