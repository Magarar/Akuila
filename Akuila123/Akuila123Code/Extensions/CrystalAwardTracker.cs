using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using STS2RitsuLib;

namespace Akuila123.Akuila123Code.Extensions;

/// <summary>
/// 天晶授予 — 跟踪上回合最后打出的牌。
/// 在 MainFile.Initialize 中初始化。
/// </summary>
internal static class CrystalAwardTracker
{
    private static CardModel? _lastCardPlayedThisTurn;
    private static CardModel? _lastCardPlayedLastTurn;
    private static bool _initialized;

    /// <summary>
    /// 获取上回合玩家打出的最后一张牌。
    /// </summary>
    public static CardModel? GetLastCardPlayedLastTurn() => _lastCardPlayedLastTurn;

    /// <summary>
    /// 订阅游戏事件以追踪卡牌打出记录。
    /// </summary>
    public static void Initialize()
    {
        if (_initialized)
            return;
        _initialized = true;

        // 战斗开始时清空记录
        RitsuLibFramework.SubscribeLifecycle<CombatStartingEvent>(_ =>
        {
            _lastCardPlayedThisTurn = null;
            _lastCardPlayedLastTurn = null;
        });

        // 玩家回合开始时，保存上回合的最后一张牌
        RitsuLibFramework.SubscribeLifecycle<SideTurnStartedEvent>(evt =>
        {
            if (evt.Side == CombatSide.Enemy)
            {
                _lastCardPlayedLastTurn = _lastCardPlayedThisTurn;
                _lastCardPlayedThisTurn = null;
            }
        });

        // 每打出一张牌，更新本回合的最后一张牌
        RitsuLibFramework.SubscribeLifecycle<CardPlayingEvent>(evt =>
        {
            var cardPlay = evt.CardPlay;
            if (cardPlay?.Card == null)
                return;
            _lastCardPlayedThisTurn = cardPlay.Card;
        });
    }
}
