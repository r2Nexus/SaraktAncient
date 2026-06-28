using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace SaraktTheCube.SaraktTheCubeCode.Enchantments;

public sealed class Dormant : SaraktTheCubeEnchantment
{
    public override bool HasExtraCardText => true;
    
    public override bool CanEnchant(CardModel card)
    {
        if (!base.CanEnchant(card))
            return false;

        if (card.Type is CardType.Status or CardType.Curse or CardType.Quest)
            return false;

        if (card.EnergyCost.CostsX)
            return false;

        if (card.Keywords.Contains(CardKeyword.Unplayable))
            return false;

        return true;
    }

    protected override void OnEnchant()
    {
        Card.AddKeyword(CardKeyword.Retain);
    }

    public override Task BeforeFlush(
        PlayerChoiceContext choiceContext,
        Player player)
    {
        if (!HasCard || Card.Owner != player)
            return Task.CompletedTask;

        if (Card.Pile?.Type != PileType.Hand)
            return Task.CompletedTask;

        ReduceCostUntilPlayed(Card);

        return Task.CompletedTask;
    }

    public override bool TryModifyKeywordsInCombat(
        CardModel card,
        ISet<CardKeyword> keywords)
    {
        if (!HasCard || card != Card)
            return false;

        if (card.EnergyCost.GetWithModifiers(CostModifiers.All) <= 0)
            return false;

        keywords.Add(CardKeyword.Unplayable);
        return true;
    }

    private static void ReduceCostUntilPlayed(CardModel card)
    {
        card.EnergyCost.AddUntilPlayed(-1,true);

        card.InvokeEnergyCostChanged();
        card.InvokeExecutionFinished();
    }
}