using MelonLoader.Utils;
using PortalsInMsz.Loaders;
using ResourceLoader.Attributes;
using ResourceLoader.Defaults;

namespace PortalsInMsz
{
    [UseDefaultLoaders]
    [RegisterLoader(typeof(HlslLoader))]
    [RegisterLoader(typeof(VideoClipLoader))]
    [RegisterLoader(typeof(ShaderLabLoader))]
    [ResourceFolder("Resources", nameof(resourceFolder))]
    public static partial class Resources
    {
        static readonly string resourceFolder = Path.Combine(MelonEnvironment.ModsDirectory, "PortalsInMsz");
    }
}
