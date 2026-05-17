using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Akuila123.Akuila123Code.CardPools;
using Akuila123.Akuila123Code.Powers;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using PersonalMod.Debu999PersonalModCode.Extensions;
using PersonalMod.PersonalModCode.CardKeywords;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace Akuila123.Akuila123Code.Cards;

/// <summary>
/// 次元干涉 — 2费能力牌。
/// 吟唱5。谢幕曲：战斗结束时，随机升级牌组中的一张牌。
/// 激奏1：升级手牌中的一张牌。
/// 升级：保留。
/// </summary>
[RegisterCard(typeof(AkuilaCardPool))]
public class DimensionalInterference : ModCardTemplate, IAccelerateCard
{
    // ===== 激奏配置 =====
    public int BaseCost => 2;
    public int AccelCost => 1;
    public bool IsAccelerateMode { get; set; }

    public override CardType Type => IsAccelerateMode ? CardType.Skill : CardType.Power;
    public override TargetType TargetType => TargetType.Self;

    protected override IEnumerable<string> RegisteredKeywordIds =>
        [MyKeywords.Chant, MyKeywords.CurtainCall, MyKeywords.Accelerate];

    public DimensionalInterference()
        : base(2, CardType.Power, CardRarity.Rare, TargetType.Self)
    {
    }

    public override CardAssetProfile AssetProfile => new(
        PortraitPath: $"res://Akuila123/images/card_portraits/{GetType().Name}.png"
    );

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("ChantCount", 5m),
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (IsAccelerateMode && !cardPlay.IsAutoPlay)
        {
            IsAccelerateMode = false;

            // 激奏：升级手牌中的一张牌

            var prefs = new CardSelectorPrefs(SelectionScreenPrompt, 1);
            var selected = (await CardSelectCmd.FromHand(choiceContext, Owner, prefs, c=> c.IsUpgradable, this)).FirstOrDefault<CardModel>();
            if (selected != null)
                CardCmd.Upgrade(selected);
            return;
        }

        // 正常模式：施加吟唱能力
        var count = (int)DynamicVars["ChantCount"].BaseValue;
        _ = await PowerCmd.Apply<DimensionalInterferencePower>(
            choiceContext,
            Owner.Creature,
            count,
            Owner.Creature,
            this
        );
    }

    protected override void OnUpgrade()
    {
        CardCmd.ApplyKeyword(this, CardKeyword.Retain);
    }
}
