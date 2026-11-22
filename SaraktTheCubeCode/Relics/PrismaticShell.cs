using System.Collections.Generic;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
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
public sealed class PrismaticShell : SaraktTheCubeRelic
{
    private const decimal StoreRatio = 0.5m;

    public override RelicRarity Rarity => RelicRarity.Ancient;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<RefractionPower>()
    ];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new PowerVar<RefractionPower>(StoreRatio)
    ];

    public override async Task AfterDamageReceived(
        PlayerChoiceContext choiceContext,
        Creature creature,
        DamageResult damageResult,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource)
    {
        bool isOwnerReceivingDamage = creature == Owner.Creature;
        bool hasDealer = dealer != null;
        bool isEnemyDealer = hasDealer && dealer!.Side != Owner.Creature.Side;
        bool isAttackDamage = props.IsPoweredAttack();
        bool wasFullyBlocked = damageResult.WasFullyBlocked;

        if (!isOwnerReceivingDamage || !isEnemyDealer || !isAttackDamage || !wasFullyBlocked)
            return;

        int blockedDamage = damageResult.TotalDamage;
        int damageToStore = blockedDamage / 2;

        if (damageToStore <= 0)
            return;

        Flash();

        await CommonActions.Apply<RefractionPower>(
            choiceContext, 
            Owner.Creature,
            null,
            damageToStore);
    }
    
    public override async Task BeforeSideTurnEnd(
        PlayerChoiceContext choiceContext,
        CombatSide side,
        IEnumerable<Creature> participants)
    {
        if (!participants.Contains<Creature>(Owner.Creature))
            return;
        await CreatureCmd.GainBlock(Owner.Creature, 4, ValueProp.Unpowered, null);
    }
}