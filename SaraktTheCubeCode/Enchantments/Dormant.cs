using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace SaraktTheCube.SaraktTheCubeCode.Enchantments;

public sealed class Dormant : SaraktTheCubeEnchantment
{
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
        RefreshDormantLock(Card);
    }

    public override Task AfterPlayerTurnStart(
        PlayerChoiceContext choiceContext,
        Player player)
    {
        if (!HasCard || Card.Owner != player)
            return Task.CompletedTask;

        ReduceCostThisCombat(Card);
        RefreshDormantLock(Card);

        return Task.CompletedTask;
    }

    private static void ReduceCostThisCombat(CardModel card)
    {
        int currentCost = card.EnergyCost.GetWithModifiers(CostModifiers.Local);

        if (currentCost <= 0)
            return;

        card.EnergyCost.SetThisCombat(currentCost - 1);
    }

    private static void RefreshDormantLock(CardModel card)
    {
        int currentCost = card.EnergyCost.GetWithModifiers(CostModifiers.Local);

        if (currentCost > 0)
        {
            card.AddKeyword(CardKeyword.Unplayable);
            return;
        }

        card.RemoveKeyword(CardKeyword.Unplayable);
    }
}