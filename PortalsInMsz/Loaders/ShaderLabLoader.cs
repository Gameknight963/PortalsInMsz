using ResourceLoader.Attributes;
using ResourceLoader.Core;
using RuntimeBundles;
using UnityEngine;

namespace PortalsInMsz.Loaders
{
    [HandlesExtensions(".shader")]
    public class ShaderLabLoader : IResourceLoader<Shader>
    {
        public Shader Load(string fullPath)
        {
            ShaderLabOptions options = new()
            {
                IncludeDirectories = new[]
                {
                    @"C:\Program Files\Unity\Hub\Editor\2022.3.62f3\Editor\Data\CGIncludes"
                }
            };
            return RuntimeBundles.Shaders.CreateShaderLab(File.ReadAllText(fullPath), options);
        }
    }
}
