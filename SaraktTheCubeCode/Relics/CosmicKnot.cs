using BaseLib.Utils;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Entities.Rngs;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Runs;
using SaraktTheCube.SaraktTheCubeCode.Enchantments;

namespace SaraktTheCube.SaraktTheCubeCode.Relics;

[Pool(typeof(SharedRelicPool))]
public sealed class CosmicKnot : SaraktTheCubeRelic
{
    private const int EntangleCount = 4;

    public override RelicRarity Rarity => RelicRarity.Ancient;

    public override bool HasUponPickupEffect => true;

    protected override IEnumerable<IHoverTip> ExtraHoverTips => HoverTipFactory.FromEnchantment<Entangled>();

    public override async Task AfterObtained()
    {
        CardSelectorPrefs prefs = new(
            CardSelectorPrefs.EnchantSelectionPrompt,
            0,EntangleCount);

        Entangled entangled = ModelDb.Enchantment<Entangled>();

        foreach (CardModel card in await CardSelectCmd.FromDeckForEnchantment(
                     Owner,
                     entangled,
                     1,
                     prefs))
        {
            CardCmd.Enchant(
                entangled.ToMutable(),
                card,
                1m);

            CardCmd.Preview(card);
        }
    }
    // public override bool TryModifyCardRewardOptionsLate(
    //     Player player,
    //     List<CardCreationResult> cardRewards,
    //     CardCreationOptions options)
    // {
    //     if (player != Owner)
    //         return false;
    //
    //     Entangled canonicalEntangled = ModelDb.Enchantment<Entangled>();
    //
    //     List<CardCreationResult> validRewards = cardRewards
    //         .Where(result => canonicalEntangled.CanEnchant(result.Card))
    //         .ToList();
    //
    //     if (validRewards.Count == 0)
    //         return false;
    //
    //     CardCreationResult? pickedReward = Owner.RunState.Rng.Niche
    //         .NextItem(validRewards);
    //
    //     if (pickedReward == null)
    //         return false;
    //
    //     CardModel card = Owner.RunState.CloneCard(pickedReward.Card);
    //
    //     CardCmd.Enchant<Entangled>(
    //         card,
    //         1m);
    //
    //     pickedReward.ModifyCard(card, this);
    //
    //     return true;
    // }
}