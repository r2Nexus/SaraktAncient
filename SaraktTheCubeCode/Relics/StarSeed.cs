using BaseLib.Utils;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.HoverTips;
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

    public override async Task AfterObtained()
    {
        CardSelectorPrefs prefs = new(
            CardSelectorPrefs.EnchantSelectionPrompt,
            DormantCount);

        Dormant dormant = ModelDb.Enchantment<Dormant>();

        foreach (CardModel card in await CardSelectCmd.FromDeckForEnchantment(
                     Owner,
                     dormant,
                     DormantCount,
                     prefs))
        {
            CardCmd.Enchant(
                dormant.ToMutable(),
                card,
                1m);

            CardCmd.Preview(card);
        }
    }

    /*
    public override bool TryModifyCardRewardOptionsLate(
        Player player,
        List<CardCreationResult> cardRewards,
        CardCreationOptions options)
    {
        if (player != Owner)
            return false;

        Dormant canonicalDormant = ModelDb.Enchantment<Dormant>();

        List<CardCreationResult> validRewards = cardRewards
            .Where(result => canonicalDormant.CanEnchant(result.Card))
            .ToList();

        if (validRewards.Count == 0)
            return false;

        CardCreationResult? pickedReward = Owner.RunState.Rng.Niche
            .NextItem(validRewards);

        if (pickedReward == null)
            return false;

        CardModel card = Owner.RunState.CloneCard(pickedReward.Card);

        CardCmd.Enchant<Dormant>(
            card,
            1m);

        pickedReward.ModifyCard(card, this);

        return true;
    }
    */
}