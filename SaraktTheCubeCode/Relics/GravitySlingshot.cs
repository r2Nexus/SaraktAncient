using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.RelicPools;

namespace SaraktTheCube.SaraktTheCubeCode.Relics;

[Pool(typeof(SharedRelicPool))]
public sealed class GravitySlingshot : SaraktTheCubeRelic
{
    private const int HeavyCost = 2;
    private const int ReplayAmount = 1;

    private bool _armed;

    public override RelicRarity Rarity => RelicRarity.Ancient;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.Static(StaticHoverTip.ReplayStatic)];

    public override Task BeforeCombatStart()
    {
        _armed = false;
        return Task.CompletedTask;
    }

    public override int ModifyCardPlayCount(
        CardModel card,
        Creature? target,
        int playCount)
    {
        if (!_armed)
            return playCount;

        if (card.Owner != Owner)
            return playCount;

        if (!CostsZero(card))
            return playCount;

        _armed = false;

        card.BaseReplayCount += ReplayAmount;
        CardCmd.Preview(card);
        Flash();

        return playCount + ReplayAmount;
    }

    public override Task AfterCardPlayed(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        CardModel card = cardPlay.Card;

        if (card.Owner != Owner)
            return Task.CompletedTask;

        if (CostsHeavy(card))
            _armed = true;

        return Task.CompletedTask;
    }

    private static bool CostsZero(CardModel card)
    {
        if (card.EnergyCost.CostsX)
            return false;

        return card.EnergyCost.GetWithModifiers(CostModifiers.All) <= 0;
    }

    private static bool CostsHeavy(CardModel card)
    {
        if (card.EnergyCost.CostsX)
            return false;

        return card.EnergyCost.GetWithModifiers(CostModifiers.All) >= HeavyCost;
    }
}