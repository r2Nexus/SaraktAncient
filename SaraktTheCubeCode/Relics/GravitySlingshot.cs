using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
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

    private static readonly Dictionary<Player, GravitySlingshot> Instances = [];

    private bool _armed;

    public override RelicRarity Rarity => RelicRarity.Ancient;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.Static(StaticHoverTip.ReplayStatic)
    ];

    public override Task BeforeCombatStart()
    {
        Instances[Owner] = this;
        SetArmed(false);

        return Task.CompletedTask;
    }

    public override int ModifyCardPlayCount(
        CardModel card,
        Creature? target,
        int playCount)
    {
        if (!ShouldTriggerFor(card))
            return playCount;

        SetArmed(false);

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
            SetArmed(true);

        return Task.CompletedTask;
    }

    public override Task AfterRemoved()
    {
        if (Instances.TryGetValue(Owner, out GravitySlingshot? relic)
            && ReferenceEquals(relic, this))
        {
            Instances.Remove(Owner);
        }

        return Task.CompletedTask;
    }

    internal static bool ShouldGlow(CardModel card)
    {
        Player? owner = card.Owner;

        if (owner == null)
            return false;

        return Instances.TryGetValue(owner, out GravitySlingshot? relic)
            && relic.ShouldTriggerFor(card);
    }

    private bool ShouldTriggerFor(CardModel card)
    {
        return _armed
            && card.Owner == Owner
            && CostsZero(card);
    }

    private void SetArmed(bool armed)
    {
        Instances[Owner] = this;

        _armed = armed;

        Status = armed
            ? RelicStatus.Active
            : RelicStatus.Normal;

        PileType.Hand.GetPile(Owner).InvokeContentsChanged();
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