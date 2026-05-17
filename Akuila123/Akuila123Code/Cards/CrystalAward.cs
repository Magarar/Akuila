using System.Collections.Generic;
using System.Threading.Tasks;
using Akuila123.Akuila123Code.CardPools;
using Akuila123.Akuila123Code.Extensions;
using Akuila123.Akuila123Code.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.ValueProps;
using PersonalMod.Debu999PersonalModCode.Extensions;
using PersonalMod.Debu999PersonalModCode.Powers;
using PersonalMod.PersonalModCode.CardKeywords;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Akuila123.Akuila123Code.Cards;

/// <summary>
/// 天晶授予 — 2费技能牌，稀有。
/// 获得你上回合打出的最后一张牌的复制。
/// 结晶1：吟唱1：获得你上回合打出的最后一张牌的复制。
/// 升级：其在本回合可以免费打出。
/// </summary>
[RegisterCard(typeof(AkuilaCardPool))]
public class CrystalAward : ModCardTemplate, ICrystallizeCard
{
    // ===== 结晶配置 =====
    public int BaseCost => 2;
    public int CrystallizeCost => 1;
    public bool IsCrystallizeMode { get; set; }

    public override CardType Type => IsCrystallizeMode ? CardType.Power : CardType.Skill;

    protected override IEnumerable<string> RegisteredKeywordIds => [MyKeywords.Crystallize, MyKeywords.Chant];

    public CrystalAward()
        : base(2, CardType.Skill, CardRarity.Rare, TargetType.Self)
    {
    }

    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"res://Akuila123/images/card_portraits/{GetType().Name}.png"
    );

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("CrystallizeCost", 1m),
        new DynamicVar("ChantCount", 1m),
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (IsCrystallizeMode && !cardPlay.IsAutoPlay)
        {
            // 结晶模式：施加吟唱能力
            var count = (int)DynamicVars["ChantCount"].BaseValue;

            var power = await PowerCmd.Apply<CrystalAwardChantPower>(
                choiceContext,
                Owner.Creature,
                count,
                Owner.Creature,
                this
            );
            power.SetUpgraded(IsUpgraded);
            IsCrystallizeMode = false;
        }
        else
        {
            // 正常模式：复制上回合最后打出的牌
            var lastCard = CrystalAwardTracker.GetLastCardPlayedLastTurn();
            if (lastCard == null)
                return;

            var copy = lastCard.CreateClone();
            if (IsUpgraded)
            {
                copy.SetToFreeThisTurn();
            }

            await CardPileCmd.AddGeneratedCardToCombat(copy, PileType.Hand, Owner);
        }
    }

    protected override void OnUpgrade()
    {
        // 升级效果由 CurrentUpgradeLevel 条件在 OnPlay 中控制
    }
}
