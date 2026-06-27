using BaseLib.Abstracts;
using BaseLib.Extensions;
using SaraktTheCube.SaraktTheCubeCode.Extensions;
using Godot;

namespace SaraktTheCube.SaraktTheCubeCode.Powers;

public abstract class SaraktTheCubePower : CustomPowerModel
{
    //Loads from SaraktTheCube/images/powers/your_power.png
    public override string CustomPackedIconPath
    {
        get
        {
            var path = $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".PowerImagePath();
            return ResourceLoader.Exists(path) ? path : "power.png".PowerImagePath();
        }
    }

    public override string CustomBigIconPath
    {
        get
        {
            var path = $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".BigPowerImagePath();
            return ResourceLoader.Exists(path) ? path : "power.png".BigPowerImagePath();
        }
    }
}