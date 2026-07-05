using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using SaraktTheCube.SaraktTheCubeCode.Relics;

namespace SaraktTheCube.SaraktTheCubeCode.ancients;


public class Sarakt : CustomAncientModel
{
    protected override OptionPools MakeOptionPools => new OptionPools(
        
        //Form pool
        [
            AncientOption<ShinyCube>(),
            AncientOption<PrismaticShell>(),
            AncientOption<StarSeed>()
        ],
        //Space pool
        [
            AncientOption<CosmicKnot>(),
            AncientOption<GravityLens>(),
            AncientOption<GravitySlingshot>()
        ],
        //Time pool
        [
            AncientOption<TemporalCrown>(),
            AncientOption<EchoShard>(),
            AncientOption<TemporalAnchor>()
        ]
    );
    
    public override bool IsValidForAct(ActModel act)
    {
        return act.ActNumber() == 2;
    }

    public override string? CustomScenePath => "res://SaraktTheCube/ancients/sarakt/sarakt_scene.tscn";
    public override string? CustomRunHistoryIconPath => "res://SaraktTheCube/ancients/sarakt/sarakt_icon.png";
    public override string? CustomRunHistoryIconOutlinePath => "res://SaraktTheCube/ancients/sarakt/sarakt_icon_outline.png";

    public override string? CustomMapIconPath => "res://SaraktTheCube/ancients/sarakt/sarakt_node.png";
    public override string? CustomMapIconOutlinePath => "res://SaraktTheCube/ancients/sarakt/sarakt_node_outline.png";
}