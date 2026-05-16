using System.Threading.Tasks;
using Akuila123.Akuila123Code.Extensions;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Cards;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Akuila123.Akuila123Code.Powers;

/// <summary>
/// 幻化成风 — 每回合限一次，打出和上一张相同类型的牌时，随机复制一张本场战斗打出过的能力牌并赋予虚无。
/// </summary>
[RegisterPower]
public class WindPower : ModPowerTemplate
{
    /// <summary>
    /// 上一次打出牌的类名（跨回合保留）。
    /// </summary>
    private string _lastCardTypeName;

    /// <summary>
    /// 本回合是否已经触发过效果。
    /// </summary>
    private bool _hasTriggeredThisTurn;

    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    public override PowerInstanceType InstanceType => PowerInstanceType.None;

    public override PowerAssetProfile AssetProfile => new(
        IconPath: $"res://Akuila123/images/powers/{GetType().Name}.png",
        BigIconPath: $"res://Akuila123/images/powers/big/{GetType().Name}.png"
    );

    /// <summary>
    /// 玩家回合开始时重置本回合触发标记。
    /// _lastCardTypeName 跨回合保留，保证上回合最后一张牌的连续性。
    /// </summary>
    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        _hasTriggeredThisTurn = false;
        _lastCardTypeName = "";
    }

    /// <summary>
    /// 每次出牌前检查：若当前牌与上一张牌类型相同且本回合未触发，则随机复制一张能力牌并赋予虚无。
    /// </summary>
    public override async Task BeforeCardPlayed(CardPlay cardPlay)
    {
        // 只响应自身所有者打出的牌
        if (cardPlay.Card.Owner.Creature != Owner)
            return;

        var currentTypeName = cardPlay.Card.GetType().Name;

        // 检查触发条件：有上一张记录、类型相同、本回合未触发
        if (!_hasTriggeredThisTurn
            && !string.IsNullOrEmpty(_lastCardTypeName)
            && currentTypeName == _lastCardTypeName)
        {
            _hasTriggeredThisTurn = true;

            var randomPower = PowerTracker.GetRandomPower();
            if (randomPower != null)
            {
                var player = cardPlay.Card.Owner;

                var copy = randomPower.CreateClone();
                CardCmd.ApplyKeyword(copy, CardKeyword.Ethereal);
                await CardPileCmd.AddGeneratedCardToCombat(copy, PileType.Hand, player);
            }
        }

        // 更新上一张牌的类型名
        _lastCardTypeName = currentTypeName;
    }
}
