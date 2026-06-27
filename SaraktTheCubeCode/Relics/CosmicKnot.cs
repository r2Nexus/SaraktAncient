using BaseLib.Utils;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.RelicPools;
using SaraktTheCube.SaraktTheCubeCode.Enchantments;

namespace SaraktTheCube.SaraktTheCubeCode.Relics;

[Pool(typeof(SharedRelicPool))]
public sealed class CosmicKnot : SaraktTheCubeRelic
{
    private const int EntangleCount = 4;

    public override RelicRarity Rarity => RelicRarity.Ancient;

    public override bool HasUponPickupEffect => true;

    protected override IEnumerable<IHoverTip> ExtraHoverTips
    {
        get => HoverTipFactory.FromEnchantment<Entangled>();
    }

    public override async Task AfterObtained()
    {
        CardSelectorPrefs prefs = new(
            CardSelectorPrefs.EnchantSelectionPrompt,
            EntangleCount);

        Entangled entangled = ModelDb.Enchantment<Entangled>();

        foreach (CardModel card in await CardSelectCmd.FromDeckForEnchantment(
                     Owner,
                     entangled,
                     EntangleCount,
                     prefs))
        {
            CardCmd.Enchant(
                entangled.ToMutable(),
                card,
                1m);

            CardCmd.Preview(card);
        }
    }
}