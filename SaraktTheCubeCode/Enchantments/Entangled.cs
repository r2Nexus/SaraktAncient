using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;
using SaraktTheCube.SaraktTheCubeCode.Util;

namespace SaraktTheCube.SaraktTheCubeCode.Enchantments;

public sealed class Entangled : SaraktTheCubeEnchantment
{
    public override bool HasExtraCardText => true;

    public override bool CanEnchant(CardModel card)
    {
        if (!base.CanEnchant(card))
            return false;

        // I would not put this on X-cost cards unless tested.
        if (card.EnergyCost.CostsX)
            return false;

        return true;
    }

    public override bool ShouldGlowGold
    {
        get
        {
            return HasCard && EntangledHelper.HasAnotherEntangledInHand(Card);
        }
    }

    public override bool TryModifyEnergyCostInCombatLate(
        CardModel card,
        decimal originalCost,
        out decimal modifiedCost)
    {
        modifiedCost = originalCost;

        if (!HasCard)
            return false;

        if (!ReferenceEquals(card, Card))
            return false;

        if (!EntangledHelper.HasAnotherEntangledInHand(Card))
            return false;

        modifiedCost = Math.Max(0m, originalCost - 1m);
        return modifiedCost != originalCost;
    }

    public override Task AfterCardChangedPiles(
        CardModel card,
        PileType oldPileType,
        AbstractModel? clonedBy)
    {
        if (!HasCard)
            return Task.CompletedTask;

        if (card.Owner != Card.Owner)
            return Task.CompletedTask;

        if (oldPileType != PileType.Hand && card.Pile?.Type != PileType.Hand)
            return Task.CompletedTask;

        card.Owner.PlayerCombatState?.RecalculateCardValues();

        return Task.CompletedTask;
    }
}