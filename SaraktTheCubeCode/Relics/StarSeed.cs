using BaseLib.Utils;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.RelicPools;
using SaraktTheCube.SaraktTheCubeCode.Enchantments;

namespace SaraktTheCube.SaraktTheCubeCode.Relics;

[Pool(typeof(SharedRelicPool))]
public sealed class StarSeed : SaraktTheCubeRelic
{
    private const int DormantCount = 4;

    public override RelicRarity Rarity => RelicRarity.Ancient;

    public override bool HasUponPickupEffect => true;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        HoverTipFactory.FromEnchantment<Dormant>();
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new CardsVar(1)
    ];

    public override async Task AfterObtained()
    {
        CardSelectorPrefs prefs = new(
            CardSelectorPrefs.EnchantSelectionPrompt,
            4,DormantCount);

        Dormant dormant = ModelDb.Enchantment<Dormant>();

        foreach (CardModel card in await CardSelectCmd.FromDeckForEnchantment(
                     Owner,
                     dormant,
                     1,
                     prefs))
        {
            CardCmd.Enchant(
                dormant.ToMutable(),
                card,
                1m);

            CardCmd.Preview(card);
        }
    }
    
    public override Decimal ModifyHandDraw(Player player, Decimal count)
    {
        return player != Owner ? count : count + DynamicVars.Cards.IntValue;
    }
}