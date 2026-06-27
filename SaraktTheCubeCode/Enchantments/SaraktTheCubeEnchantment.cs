using BaseLib.Abstracts;
using BaseLib.Extensions;
using Godot;
using SaraktTheCube.SaraktTheCubeCode.Extensions;

namespace SaraktTheCube.SaraktTheCubeCode.Enchantments;

public abstract class SaraktTheCubeEnchantment : CustomEnchantmentModel
{
    protected override string? CustomIconPath
    {
        get
        {
            var path = $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png"
                .EnchantmentImagePath();

            if (ResourceLoader.Exists(path))
                return path;

            var fallback = "enchantment.png".EnchantmentImagePath();

            return ResourceLoader.Exists(fallback)
                ? fallback
                : null;
        }
    }
}