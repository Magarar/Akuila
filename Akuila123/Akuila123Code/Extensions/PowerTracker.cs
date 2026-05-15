// PowerTracker - 本场战斗中能力牌打出追踪器
// 记录所有已打出的能力牌，方便后续获取副本或进行其他操作。
// 战斗结束后自动重置。
//
// 使用方式：
// 1. 在 MainFile.Initialize 中调用 PowerTracker.Initialize()
// 2. 在任意卡牌逻辑中：
//    - PowerTracker.PlayedPowerTypeNames → 获取已打出能力牌的类名列表
//    - PowerTracker.PlayedPowerCards    → 获取已打出能力牌的原始引用
//    - PowerTracker.GetPlayedPowerCount() → 获取本场已打出能力牌总数
//    - PowerTracker.GetLatestPowerCard()  → 获取最近打出的能力牌
//    - PowerTracker.WasPowerPlayed(typeName) → 检查某类能力牌是否已打出
//
// 创建副本示例（外部代码）：
//   var latestPower = PowerTracker.GetLatestPowerCard();
//   if (latestPower != null) {
//       var copy = latestPower.MutableClone(); // 创建可变副本
//   }

using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Random;
using PersonalMod.Debu999PersonalModCode.Extensions;
using STS2RitsuLib;

namespace Akuila123.Akuila123Code.Extensions;

/// <summary>
/// 能力牌追踪器。
/// 本场战斗中每打出一张能力牌，记录其类名和 CardModel 引用，
/// 战斗结束后自动清空。
/// </summary>
public static class PowerTracker
{
    // 记录所有已打出能力牌的类名（字符串标识，可用于反射创建）
    private static readonly List<string> _playedPowerTypeNames = [];

    // 记录所有已打出能力牌的 CardModel 引用（可直接调用 MutableClone）
    private static readonly List<CardModel> _playedPowerCards = [];
    
    //本回合
    private static readonly List<CardModel> _playedPowerCardsThisTurn = [];

    private static bool _initialized;
    
    /// <summary>
    /// 本场已打出的能力牌 CardModel 引用列表（按打出顺序）。
    /// 注意：卡牌打出后会进入弃牌堆，引用仍然有效但状态可能变化。
    /// 可直接调用 .MutableClone() 创建副本。
    /// </summary>
    public static IReadOnlyList<CardModel> PlayedPowerCards => _playedPowerCards.AsReadOnly();
    
    
    // 本回合
    public static IReadOnlyList<CardModel> PlayedPowerCardsThisTurn => _playedPowerCardsThisTurn.AsReadOnly();

    /// <summary>
    /// 初始化 PowerTracker，订阅生命周期事件。
    /// 必须在 MainFile.Initialize 中调用。
    /// </summary>
    public static void Initialize()
    {
        if (_initialized)
            return;
        _initialized = true;

        // 战斗开始时清空记录
        RitsuLibFramework.SubscribeLifecycle<CombatStartingEvent>(_ =>
        {
            _playedPowerTypeNames.Clear();
            _playedPowerCards.Clear();
            _playedPowerCardsThisTurn.Clear();
        });
        
        RitsuLibFramework.SubscribeLifecycle<SideTurnStartedEvent>(evt =>
        {
            if(evt.Side == CombatSide.Player)
                _playedPowerCardsThisTurn.Clear();
        });

        // 出牌后检查是否为能力牌
        RitsuLibFramework.SubscribeLifecycle<CardPlayingEvent>(evt =>
        {
            var cardPlay = evt.CardPlay;
            if (cardPlay?.Card == null)
                return;

            MainFile.Logger.Warn($"try {cardPlay.Card.GetType().Name}");
            // 只记录能力牌
            bool canAdd;
            if(cardPlay.Card.Type == CardType.Power)
                canAdd = true;
            else if (cardPlay.Card is ICrystallizeCard { IsCrystallizeMode: true })
            {
                canAdd = true;
            }
            else
                canAdd = false;
            
            if (canAdd)
            {
                MainFile.Logger.Warn($"{cardPlay.Card.GetType().Name}");
                var card = cardPlay.Card;
                _playedPowerTypeNames.Add(card.GetType().Name);
                _playedPowerCards.Add(card);
                _playedPowerCardsThisTurn.Add(card);
            }
        });
    }

    /// <summary>
    /// 获取本场战斗中已打出的能力牌总数。
    /// </summary>
    public static int GetPlayedPowerCount()
    {
        return _playedPowerTypeNames.Count;
    }

    /// <summary>
    /// 获取最近打出的能力牌，若没有则返回 null。
    /// </summary>
    public static CardModel? GetLatestPowerCard()
    {
        return _playedPowerCards.Count > 0 ? _playedPowerCards[^1] : null;
    }

    /// <summary>
    /// 获取最近打出的能力牌类名，若没有则返回 null。
    /// 可用于创建该类型的全新实例。
    /// </summary>
    public static string? GetLatestPowerTypeName()
    {
        return _playedPowerTypeNames.Count > 0 ? _playedPowerTypeNames[^1] : null;
    }

    /// <summary>
    /// 检查指定的能力牌类型是否在本场战斗中被打出过。
    /// </summary>
    /// <param name="typeName">能力牌的类名（如 "MyPowerCard"）</param>
    public static bool WasPowerPlayed(string typeName)
    {
        return _playedPowerTypeNames.Contains(typeName);
    }

    /// <summary>
    /// 随机获取 X 张本场战斗中打出过的能力牌的副本（MutableClone），不重复返回同类卡牌。
    /// </summary>
    /// <param name="repeat">是否允许返回同类卡牌副本（true=完全随机，可能重复；false=按种类去重）</param>
    public static List<CardModel> GetRandomPowerCopies(int count, bool repeat = false)
    {
        if (count <= 0 || _playedPowerCards.Count == 0)
            return [];

        List<CardModel> uniqueCards;
        if (repeat)
        {
            uniqueCards = _playedPowerCards;
        }
        else
        {
            // 按类名去重，保留最近一次打出的实例
            var latestByType = new Dictionary<string, CardModel>();
            for (var i = _playedPowerCards.Count - 1; i >= 0; i--)
            {
                var card = _playedPowerCards[i];
                var typeName = _playedPowerTypeNames[i];
                latestByType.TryAdd(typeName, card);
            }
            uniqueCards = latestByType.Values.ToList();
        }

        // 复制一份然后用 STS2 原生 Rng 做洗牌（Shuffle 是就地操作）
        var shuffled = uniqueCards.ToList();
        Rng.Chaotic.Shuffle(shuffled);

        // 取前 min(count, shuffled.Count) 张并创建副本
        var takeCount = Math.Min(count, shuffled.Count);
        return shuffled.Take(takeCount).Select(c => (CardModel)c.MutableClone()).ToList();
    }
    
    /// <summary>
    /// 从已打出的能力牌中随机返回一张，若没有则返回 null。
    /// </summary>
    public static CardModel? GetRandomPower()
    {
        if (_playedPowerCards.Count == 0)
            return null;

        return Rng.Chaotic.NextItem(_playedPowerCards);
    }
    
}
