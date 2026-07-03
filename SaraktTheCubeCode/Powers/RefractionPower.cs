using System.Collections.Generic;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace SaraktTheCube.SaraktTheCubeCode.Powers;
public sealed class RefractionPower : SaraktTheCubePower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterDamageReceived(
        PlayerChoiceContext choiceContext,
        Creature creature,
        DamageResult damageResult,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource)
    {
        bool isOwnerReceivingDamage = creature == Owner;
        bool hasDealer = dealer != null;
        bool isEnemyDealer = hasDealer && dealer!.Side != Owner.Side;
        bool isAttackDamage = props.IsPoweredAttack();
        bool tookUnblockedDamage = damageResult.UnblockedDamage > 0;

        if (!isOwnerReceivingDamage || !isEnemyDealer || !isAttackDamage || !tookUnblockedDamage)
            return;

        decimal damageToDeal = Amount;

        if (damageToDeal <= 0)
            return;

        Flash();

        await PowerCmd.ModifyAmount(
            choiceContext,
            this,
            -damageToDeal,
            null,
            null);

        await CreatureCmd.Damage(
            choiceContext,
            dealer!,
            damageToDeal,
            ValueProp.Unpowered | ValueProp.SkipHurtAnim,
            null,
            null);
    }
}