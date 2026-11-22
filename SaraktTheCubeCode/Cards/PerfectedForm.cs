using BaseLib.Extensions;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.CardPools;
using SaraktTheCube.SaraktTheCubeCode.Powers;

namespace SaraktTheCube.SaraktTheCubeCode.Cards;

[Pool(typeof(EventCardPool))]
public class PerfectedForm() : SaraktTheCubeCard(2,
    CardType.Power, CardRarity.Ancient,
    TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new PowerVar<PerfectionPower>(3)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await CommonActions.ApplySelf<PerfectionPower>(choiceContext,this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Power<PerfectionPower>().UpgradeValueBy(1);
    }
}