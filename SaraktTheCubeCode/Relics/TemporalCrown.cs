using BaseLib.Audio;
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
using MegaCrit.Sts2.Core.ValueProps;
using SaraktTheCube.SaraktTheCubeCode.Powers;

namespace SaraktTheCube.SaraktTheCubeCode.Relics;

[Pool(typeof(SharedRelicPool))]
public sealed class TemporalCrown : SaraktTheCubeRelic
{
    private const decimal TemporalGain = 1m;

    public override RelicRarity Rarity => RelicRarity.Ancient;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<TemporalPower>()
    ];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new PowerVar<TemporalPower>(TemporalGain)
    ];

    public override async Task AfterCardDrawn(
        PlayerChoiceContext choiceContext,
        CardModel card,
        bool fromHandDraw)
    {
        bool isOwnCard = card.Owner == Owner;

        if (!isOwnCard)
            return;

        await CommonActions.Apply<TemporalPower>(
            choiceContext,
            Owner.Creature,
            this, true);

        await TryConsumeTemporal(choiceContext);
    }

    public override async Task AfterDamageReceived(
        PlayerChoiceContext choiceContext,
        Creature creature,
        DamageResult damageResult,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource)
    {
        await TryConsumeTemporal(choiceContext);
    }

    private async Task TryConsumeTemporal(PlayerChoiceContext choiceContext)
    {
        TemporalPower? temporal = Owner.Creature.GetPower<TemporalPower>();

        if (temporal == null)
            return;

        int temporalAmount = temporal.Amount;

        if (temporalAmount <= 0)
            return;

        Creature? target = FindTemporalTarget(temporalAmount);

        if (target == null)
            return;

        Flash();

        ModAudio.PlaySoundInRun(
            "res://SaraktTheCube/sfx/temporal_bell.ogg",
            volumeAdd: 8f,
            pitchVariation: 0.04f,
            basePitch: 1.00f);
        
        await CreatureCmd.Damage(
            choiceContext,
            target,
            temporalAmount,
            ValueProp.Unblockable | ValueProp.Unpowered,
            null,
            null);
        
        await PowerCmd.ModifyAmount(
            choiceContext,
            temporal,
            -temporalAmount,
            null,
            null);
    }

    private Creature? FindTemporalTarget(int temporalAmount)
    {
        if (Owner.Creature.CombatState == null)
            return null;

        IReadOnlyList<Creature> hittableEnemies = Owner.Creature
            .CombatState
            .HittableEnemies;

        if (hittableEnemies.Count == 0)
            return null;

        Creature? weakestEnemy = hittableEnemies.MinBy(enemy => enemy.CurrentHp);

        if (weakestEnemy == null)
            return null;

        int enemyHp = weakestEnemy.CurrentHp;
        bool temporalExceedsHp = temporalAmount > enemyHp;

        if (!temporalExceedsHp)
            return null;

        return weakestEnemy;
    }
}