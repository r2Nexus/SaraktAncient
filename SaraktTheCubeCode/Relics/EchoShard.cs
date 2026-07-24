using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.RelicPools;

namespace SaraktTheCube.SaraktTheCubeCode.Relics;

[Pool(typeof(SharedRelicPool))]
public sealed class EchoShard : SaraktTheCubeRelic
{
    private CardModel? _firstAttackThisTurn;
    private bool _isReplaying;

    public override RelicRarity Rarity => RelicRarity.Ancient;

    public override Task AfterPlayerTurnStart(
        PlayerChoiceContext choiceContext,
        Player player)
    {
        if (player == Owner)
            _firstAttackThisTurn = null;

        return Task.CompletedTask;
    }

    public override Task AfterCardPlayed(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        if (_isReplaying)
            return Task.CompletedTask;

        if (_firstAttackThisTurn != null)
            return Task.CompletedTask;

        CardModel card = cardPlay.Card;

        if (card.Owner != Owner)
            return Task.CompletedTask;

        if (card.Type != CardType.Attack)
            return Task.CompletedTask;

        // This prevents Echo Shard from storing its own replay, Mayhem-style plays,
        // and similar automatic effects.
        if (cardPlay.IsAutoPlay)
            return Task.CompletedTask;

        _firstAttackThisTurn = card;

        return Task.CompletedTask;
    }

    public override async Task AfterAutoPostPlayPhaseEntered(
        PlayerChoiceContext choiceContext,
        Player player)
    {
        if (player != Owner)
            return;

        CardModel? cardToReplay = _firstAttackThisTurn;
        _firstAttackThisTurn = null;

        if (cardToReplay == null)
            return;

        if (Owner.Creature.CombatState == null)
            return;

        Creature? target = PickReplayTarget(cardToReplay);

        if (NeedsEnemyTarget(cardToReplay) && target == null)
            return;

        Flash();

        CardModel dupe = cardToReplay.CreateDupe(Owner);

        _isReplaying = true;
        try
        {
            await dupe.OnPlayWrapper(
                choiceContext,
                target,
                isAutoPlay: true,
                resources: default);
        }
        finally
        {
            _isReplaying = false;
        }
    }

    private Creature? PickReplayTarget(CardModel card)
    {
        if (!NeedsEnemyTarget(card))
            return null;

        List<Creature> enemies = Owner.Creature.CombatState
            .HittableEnemies
            .Where(enemy => card.IsValidTarget(enemy))
            .ToList();

        if (enemies.Count == 0)
            return null;

        return enemies[Random.Shared.Next(enemies.Count)];
    }

    private static bool NeedsEnemyTarget(CardModel card)
    {
        return card.TargetType == TargetType.AnyEnemy;
    }
}