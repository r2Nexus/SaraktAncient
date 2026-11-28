using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using SaraktTheCube.SaraktTheCubeCode.ancients;
using SaraktTheCube.SaraktTheCubeCode.RerollTheAncients;

namespace SaraktTheCube.SaraktTheCubeCode.Patches;

[HarmonyPatch(typeof(ModelDb), "Init")]
public class RerollDownsideRegistration
{
    [HarmonyPostfix]
    public static void Postfix()
    {
        if (!RerollInterop.IsLoaded)
            return;
        
        RerollInterop.RegisterDownside(
            ModelDb.GetId<Sarakt>(),
            () => ModelDb.Relic<Circlet>()
                .Description.GetFormattedText(),
            RelicCmd.Obtain<Circlet>,
            HoverTipFactory.FromRelic<Circlet>
        );
    }
}