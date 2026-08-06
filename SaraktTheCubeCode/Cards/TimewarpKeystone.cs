using BaseLib.Cards.Variables;
using BaseLib.Extensions;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Powers;

namespace SaraktTheCube.SaraktTheCubeCode.Cards;


[Pool(typeof(EventCardPool))]
public sealed class TimewarpKeystone() : SaraktTheCubeCard(
    1,
    CardType.Skill,
    CardRarity.Ancient,
    TargetType.Self)
{
    private PileSave? _save;

    public override IEnumerable<CardKeyword> CanonicalKeywords =>
    [
        CardKeyword.Retain
    ];
    
    protected override void AddExtraArgsToDescription(LocString description)
    {
        base.AddExtraArgsToDescription(description);

        description.Add("HasSavedState", _save != null);
    }
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new ExhaustiveVar(2)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        if (_save == null)
        {
            _save = PileSave.Capture(Owner, this);
            return;
        }

        await _save.Restore(Owner);
        _save = null;
    }

    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
    }

    private sealed class PileSave
    {
        private readonly List<CardModel> _hand;
        private readonly List<CardModel> _draw;
        private readonly List<CardModel> _discard;

        private readonly HashSet<CardModel> _originalSavedCards;

        private PileSave(
            List<CardModel> hand,
            List<CardModel> draw,
            List<CardModel> discard,
            HashSet<CardModel> originalSavedCards)
        {
            _hand = hand;
            _draw = draw;
            _discard = discard;
            _originalSavedCards = originalSavedCards;
        }

        public static PileSave Capture(
            Player owner,
            CardModel sourceCard)
        {
            List<CardModel> originalHand = CopyPile(
                PileType.Hand.GetPile(owner),
                sourceCard);

            List<CardModel> originalDraw = CopyPile(
                PileType.Draw.GetPile(owner),
                sourceCard);

            List<CardModel> originalDiscard = CopyPile(
                PileType.Discard.GetPile(owner),
                sourceCard);

            HashSet<CardModel> originalSavedCards = new();

            AddCards(originalSavedCards, originalHand);
            AddCards(originalSavedCards, originalDraw);
            AddCards(originalSavedCards, originalDiscard);

            return new PileSave(
                CloneCards(owner, originalHand),
                CloneCards(owner, originalDraw),
                CloneCards(owner, originalDiscard),
                originalSavedCards);
        }

        public async Task Restore(Player owner)
        {
            List<CardModel> cardsToVoid = new();

            AddPileCards(cardsToVoid, PileType.Hand.GetPile(owner));
            AddPileCards(cardsToVoid, PileType.Draw.GetPile(owner));
            AddPileCards(cardsToVoid, PileType.Discard.GetPile(owner));

            AddOriginalSavedCards(cardsToVoid, PileType.Exhaust.GetPile(owner));
            AddOriginalSavedCards(cardsToVoid, PileType.Play.GetPile(owner));

            if (cardsToVoid.Count > 0)
                await CardPileCmd.RemoveFromCombat(
                    cardsToVoid.Distinct().ToList(),
                    skipVisuals: false);

            await RestorePile(owner, _hand, PileType.Hand);
            await RestorePile(owner, _draw, PileType.Draw);
            await RestorePile(owner, _discard, PileType.Discard);

            await Cmd.Wait(0.01f);
            ForcePileUiRefresh(owner);
        }

        private static List<CardModel> CopyPile(
            CardPile pile,
            CardModel sourceCard)
        {
            List<CardModel> result = new();

            foreach (CardModel card in pile.Cards)
            {
                if (card != sourceCard)
                    result.Add(card);
            }

            return result;
        }

        private static List<CardModel> CloneCards(
            Player owner,
            List<CardModel> cards)
        {
            List<CardModel> result = new();

            foreach (CardModel card in cards)
            {
                CardModel clone = owner.RunState.CloneCard(card);

                if (clone.Pile != null)
                    clone.RemoveFromCurrentPile();

                // Preserve the link to the real deck card for permanent growth logic.
                clone.DeckVersion = card.DeckVersion;

                result.Add(clone);
            }

            return result;
        }

        private static async Task RestorePile(
            Player owner,
            List<CardModel> cards,
            PileType pileType)
        {
            var combatState = owner.Creature.CombatState;

            if (combatState == null)
                return;

            foreach (CardModel snapshotCard in cards)
            {
                CardModel combatCard = combatState.CloneCard(snapshotCard);

                combatCard.DeckVersion = snapshotCard.DeckVersion;
                combatCard.ExhaustOnNextPlay = false;
                combatCard.CurrentTarget = null;
                combatCard.CurrentPlayIndex = 0;

                await CardPileCmd.AddGeneratedCardToCombat(
                    combatCard,
                    pileType,
                    owner,
                    CardPilePosition.Bottom);
            }
        }

        private static void AddCards(
            HashSet<CardModel> target,
            List<CardModel> cards)
        {
            foreach (CardModel card in cards)
                target.Add(card);
        }

        private static void AddPileCards(
            List<CardModel> target,
            CardPile pile)
        {
            foreach (CardModel card in pile.Cards)
                target.Add(card);
        }

        private void AddOriginalSavedCards(
            List<CardModel> target,
            CardPile pile)
        {
            foreach (CardModel card in pile.Cards)
            {
                if (_originalSavedCards.Contains(card))
                    target.Add(card);
            }
        }
        
        private static void ForcePileUiRefresh(Player owner)
        {
            RefreshPile(PileType.Hand.GetPile(owner));
            RefreshPile(PileType.Draw.GetPile(owner));
            RefreshPile(PileType.Discard.GetPile(owner));
            RefreshPile(PileType.Exhaust.GetPile(owner));
            RefreshPile(PileType.Play.GetPile(owner));
        }

        private static void RefreshPile(CardPile pile)
        {
            pile.InvokeContentsChanged();
            pile.InvokeCardRemoveFinished();
            pile.InvokeCardAddFinished();
        }
    }
}