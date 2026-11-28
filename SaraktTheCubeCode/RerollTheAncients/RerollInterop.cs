using BaseLib.Utils.ModInterop;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Modding;
using MegaCrit.Sts2.Core.Models;

namespace SaraktTheCube.SaraktTheCubeCode.RerollTheAncients;

public static class RerollInterop
{
    private const string ModId = "RerollTheAncients";

    private const string TargetNamespace =
        "RerollTheAncients.RerollTheAncientsCode.Mechanics";

    public static bool IsLoaded =>
        ModManager.GetLoadedMods().Any(
            mod => mod.manifest?.id == ModId);

    [ModInterop(ModId, TargetNamespace + ".AncientDownsides")]
    public static class Registration
    {
        [InteropTarget(TargetNamespace + ".AncientDownside")]
        public class AncientDownside : InteropClassWrapper
        {
            public AncientDownside(
                Func<string> describe,
                Func<Player, Task> apply)
            {
            }

            public Func<IEnumerable<IHoverTip>> GetHoverTips
            {
                get => () => [];
                set { }
            }
        }

        public static void RegisterDownside(
            ModelId ancientId,
            object downside)
        {
            // Sans Undertale
        }
    }

    public static bool RegisterDownside(
        ModelId ancientId,
        Func<string> describe,
        Func<Player, Task> apply,
        Func<IEnumerable<IHoverTip>>? hoverTips = null)
    {
        if (!IsLoaded)
            return false;

        var downside = new Registration.AncientDownside(
            describe,
            apply);

        if (hoverTips != null)
            downside.GetHoverTips = hoverTips;

        Registration.RegisterDownside(
            ancientId,
            downside.Value);

        return true;
    }
}