using BaseLib.Cards.Variables;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;

namespace SaraktTheCube.SaraktTheCubeCode.Powers;

public class PerfectionPower : SaraktTheCubePower
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DisplayVar<PerfectionPower>(
            "VigorAmount",
            power => power.Amount.ToString())
    ];

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterPlayerTurnStartLate(
        PlayerChoiceContext choiceContext,
        Player player)
    {
        if (player.Creature != Owner)
            return;

        int buffCount = CountUniqueBuffs();
        int vigorAmount = Amount * buffCount;

        if (vigorAmount <= 0)
            return;

        Flash();

        await CommonActions.Apply<VigorPower>(
            choiceContext,
            Owner,
            null,
            vigorAmount);
    }

    private int CountUniqueBuffs()
    {
        return Owner.Powers
            .Where(power => power.Type == PowerType.Buff)
            .Select(power => power.GetType())
            .Distinct()
            .Count();
    }
}