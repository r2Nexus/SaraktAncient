using Godot;
using LovecsVfxLibCode.Vfx.Auras;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace SaraktTheCube.SaraktTheCubeCode.Powers;

public sealed class CollapsePower : SaraktTheCubePower
{
    public override PowerType Type => PowerType.Debuff;

    public override PowerStackType StackType => PowerStackType.Counter;

    protected override object InitInternalData()
        => new Data();
    
    private const decimal AuraAmountCap = 30m;

    public override Task AfterApplied(Creature? applier, CardModel? cardSource)
    {
        this.WithAura(LovecAuras.Guard)
            .WithKey("SaraktTheCube:CollapsePower")
            .Configure(aura =>
            {
                aura.UsePowerIcon();
                aura.Set(VfxSlots.Tint, Colors.MediumPurple);
                aura.SetParticleScale("iconScale", 0.45f);

                aura.SetPowerAmountRange(
                    AuraMin,
                    AuraMax);
            });

        return base.AfterApplied(applier, cardSource);
    }

    private decimal AuraMin()
    {
        Data data = GetInternalData<Data>();
        return data.UsedThisTurn ? Amount + 1m : 0m;
    }

    private decimal AuraMax()
    {
        Data data = GetInternalData<Data>();
        return data.UsedThisTurn ? Amount + 2m : AuraAmountCap;
    }

    public override async Task AfterPlayerTurnStartLate(PlayerChoiceContext choiceContext, Player player)
    {
        if (Owner == player.Creature)
        {
            Data data = GetInternalData<Data>();
            data.UsedThisTurn = false;
            data.ActiveCommand = null;
            data.CommandToConsume = null;
        }
    }

    public override Task BeforeAttack(AttackCommand command)
    {
        Data data = GetInternalData<Data>();

        if (data.UsedThisTurn)
            return Task.CompletedTask;

        if (!command.DamageProps.IsPoweredAttack())
            return Task.CompletedTask;

        if (command.Attacker!.Side == Owner.Side)
            return Task.CompletedTask;

        if (command.ModelSource is not CardModel { Type: CardType.Attack })
            return Task.CompletedTask;

        data.ActiveCommand = command;

        return Task.CompletedTask;
    }

    public override decimal ModifyDamageAdditive(
        Creature? target,
        Decimal amount,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource,
        CardPlay? cardPlay)
    {
        if (target != Owner)
            return 0m;

        if (dealer == null || dealer.Side == Owner.Side)
            return 0m;

        if (cardSource == null || cardSource.Type != CardType.Attack)
            return 0m;

        if (!props.IsPoweredAttack())
            return 0m;

        Data data = GetInternalData<Data>();

        if (data.UsedThisTurn || data.ActiveCommand == null)
            return 0m;

        if (data.ActiveCommand.ModelSource is CardModel activeCard && activeCard != cardSource)
            return 0m;

        data.CommandToConsume = data.ActiveCommand;
        return Amount;
    }

    public override Task AfterAttack(
        PlayerChoiceContext choiceContext,
        AttackCommand command)
    {
        Data data = GetInternalData<Data>();

        if (command == data.CommandToConsume)
        {
            data.UsedThisTurn = true;
            data.CommandToConsume = null;
        }

        if (command == data.ActiveCommand)
            data.ActiveCommand = null;

        return Task.CompletedTask;
    }

    private sealed class Data
    {
        public bool UsedThisTurn;
        public AttackCommand? ActiveCommand;
        public AttackCommand? CommandToConsume;
    }
}