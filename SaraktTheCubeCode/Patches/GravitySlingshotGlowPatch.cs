using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;
using SaraktTheCube.SaraktTheCubeCode.Relics;

namespace SaraktTheCube.SaraktTheCubeCode.Patches;

[HarmonyPatch(
    typeof(CardModel),
    nameof(CardModel.ShouldGlowGold),
    MethodType.Getter)]
internal static class GravitySlingshotGlowPatch
{
    private static void Postfix(
        CardModel __instance,
        ref bool __result)
    {
        if (!__result)
            __result = GravitySlingshot.ShouldGlow(__instance);
    }
}