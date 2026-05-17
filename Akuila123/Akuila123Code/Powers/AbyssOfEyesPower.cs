using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Cards;
using PersonalMod.Debu999PersonalModCode.Extensions;
using STS2RitsuLib;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Akuila123.Akuila123Code.Powers;

/// <summary>
/// 天眼 — 每当你打出一张能力牌，将一张相同的复制牌加入弃牌堆。
/// 使用 CardPlayingEvent 钩子，AddGeneratedCardToCombat 本身有效，
/// 但弃牌堆 UI 不自动刷新，需要 CardCmd.PreviewCardPileAdd 触发更新。
/// </summary>
[RegisterPower]
public class AbyssOfEyesPower : ModPowerTemplate
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    public override PowerInstanceType InstanceType => PowerInstanceType.None;

    public override PowerAssetProfile AssetProfile => new(
        IconPath: $"res://Akuila123/images/powers/{GetType().Name}.png",
        BigIconPath: $"res://Akuila123/images/powers/big/{GetType().Name}.png"
    );

    static AbyssOfEyesPower()
    {
        RitsuLibFramework.SubscribeLifecycle<CardPlayingEvent>(OnCardPlaying);
    }

    private static async void OnCardPlaying(CardPlayingEvent evt)
    {
        var cardPlay = evt.CardPlay;
        if (cardPlay?.Card == null)
            return;

        var player = cardPlay.Card.Owner;
        if (player?.Creature == null)
            return;

        // 只响应能力牌
        if (cardPlay.Card.Type != CardType.Power && cardPlay.Card is not ICrystallizeCard { IsCrystallizeMode: true })
            return;

        // 检查玩家是否持有 AbyssOfEyesPower
        if (player.Creature.Powers.OfType<AbyssOfEyesPower>().FirstOrDefault() == null)
            return;

        // 创建复制品加入弃牌堆
        var copy = cardPlay.Card.CreateClone();
        var result = await CardPileCmd.AddGeneratedCardToCombat(copy, PileType.Discard, player);

        // 手动刷新弃牌堆 UI
        CardCmd.PreviewCardPileAdd([result]);
    }
}
