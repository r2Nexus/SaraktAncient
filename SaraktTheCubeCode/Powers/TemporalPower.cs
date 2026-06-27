using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Models;

namespace SaraktTheCube.SaraktTheCubeCode.Powers;


public sealed class TemporalPower : SaraktTheCubePower
{
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;
}