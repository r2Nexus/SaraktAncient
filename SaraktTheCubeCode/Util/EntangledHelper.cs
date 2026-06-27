using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;
using SaraktTheCube.SaraktTheCubeCode.Enchantments;

namespace SaraktTheCube.SaraktTheCubeCode.Util;

public static class EntangledHelper
{
    public static bool IsEntangled(CardModel? card)
    {
        return card?.Enchantment is Entangled;
    }

    public static bool HasAnotherEntangledInHand(CardModel card)
    {
        if (!IsEntangled(card))
            return false;

        CardPile hand = PileType.Hand.GetPile(card.Owner);

        foreach (CardModel otherCard in hand.Cards)
        {
            if (ReferenceEquals(otherCard, card))
                continue;

            if (IsEntangled(otherCard))
                return true;
        }

        return false;
    }
}