using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.RelicPools;
using SaraktTheCube.SaraktTheCubeCode.Cards;
using SaraktTheCube.SaraktTheCubeCode.Enchantments;

namespace SaraktTheCube.SaraktTheCubeCode.Relics;

[Pool(typeof(SharedRelicPool))]
public sealed class TemporalAnchor : SaraktTheCubeRelic
{
    public override RelicRarity Rarity => RelicRarity.Ancient;
    
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromCard<TimewarpKeystone>()
    ];

    public override async Task AfterObtained()
    {
        CardModel cardTemplate = ModelDb.Card<TimewarpKeystone>();

        CardModel card = Owner.RunState.CreateCard(
            cardTemplate,
            Owner);

        var addResult = await CardPileCmd.Add(
            card,
            PileType.Deck);

        CardCmd.PreviewCardPileAdd(
            addResult,
            2f);
    }
}