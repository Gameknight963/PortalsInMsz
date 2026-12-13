using ResourceLoader.Attributes;
using ResourceLoader.Core;
using UnityEngine;

namespace PortalsInMsz.Loaders
{
    [HandlesExtensions(".hlsl")]
    public class HlslLoader : IResourceLoader<Shader>
    {
        public Shader Load(string fullPath)
        {
            return RuntimeBundles.Shaders.Create(File.ReadAllText(fullPath));
        }
    }
}
