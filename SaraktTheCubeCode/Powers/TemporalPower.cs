using Godot;
using LovecsVfxLibCode.Vfx.Auras;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Models;

namespace SaraktTheCube.SaraktTheCubeCode.Powers;

public sealed class TemporalPower : SaraktTheCubePower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override Task AfterApplied(Creature? applier, CardModel? cardSource)
    {
        this.WithAura(LovecAuras.Focus)
            .WithKey("SaraktTheCube:TemporalPower")
            .Configure(aura =>
            {
                aura.UsePowerIcon();
                aura.Set(VfxSlots.Tint, Colors.Cyan);
                aura.SetParticleScale("iconScale",0.18f);

                aura.SetPowerAmountRange(
                    () => 0m,
                    GetLowestEnemyHp);
            });

        return base.AfterApplied(applier, cardSource);
    }

    private decimal GetLowestEnemyHp()
    {
        if (Owner?.CombatState == null)
            return Math.Max(1m, DisplayAmount);

        decimal? lowestHp = Owner.CombatState
            .HittableEnemies
            .Where(enemy => !enemy.IsDead)
            .Select(enemy => (decimal?)enemy.CurrentHp)
            .Min();

        return Math.Max(1m, lowestHp ?? DisplayAmount);
    }
}