using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Saves.Runs;
using SaraktTheCube.SaraktTheCubeCode.Powers;

namespace SaraktTheCube.SaraktTheCubeCode.Relics;

[Pool(typeof(SharedRelicPool))]
public sealed class GravityLens : SaraktTheCubeRelic
{
    private const int AttacksPerTrigger = 4;
    private const decimal CollapseAmount = 4m;

    private int _attacksPlayed;

    public override RelicRarity Rarity => RelicRarity.Ancient;

    public override bool ShowCounter => true;

    public override int DisplayAmount => AttacksPlayed;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<CollapsePower>()
    ];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new PowerVar<CollapsePower>(CollapseAmount)
    ];

    [SavedProperty]
    private int AttacksPlayed
    {
        get => _attacksPlayed;
        set
        {
            AssertMutable();

            _attacksPlayed = value % AttacksPerTrigger;

            UpdateDisplay();
        }
    }

    public override async Task AfterCardPlayed(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        CardModel card = cardPlay.Card;
        bool isAttack = card.Type == CardType.Attack;
        bool isOwnedByPlayer = card.Owner == Owner;

        if (!isAttack || !isOwnedByPlayer)
            return;

        NotifyAttackPlayed();

        bool shouldApplyCollapse = AttacksPlayed == 0;

        if (!shouldApplyCollapse)
            return;

        await DoActivateVisuals();

        if (card.CombatState != null)
        {
            List<Creature> enemies = card.CombatState
                .HittableEnemies
                .ToList();

            if (enemies.Count == 0)
                return;

            Creature? target = Owner.RunState.Rng.CombatTargets.NextItem(enemies);
            await CommonActions.Apply<CollapsePower>(choiceContext,target!,this );
        }
    }

    private void NotifyAttackPlayed()
    {
        AttacksPlayed++;
    }

    private void UpdateDisplay()
    {
        bool isAboutToTrigger = AttacksPlayed == AttacksPerTrigger - 1;

        Status = isAboutToTrigger
            ? RelicStatus.Active
            : RelicStatus.Normal;

        InvokeDisplayAmountChanged();
    }

    private async Task DoActivateVisuals()
    {
        Flash();

        await Cmd.Wait(0.2f);
    }
}