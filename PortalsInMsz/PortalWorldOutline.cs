using System.Reflection;
using UnityEngine;

namespace PortalsInMsz
{
    public sealed class PortalWorldOutline : MonoBehaviour
    {
        static readonly FieldInfo RuntimeMaterialField = typeof(WorldOutline).GetField(
            "runtimeMat", BindingFlags.Instance | BindingFlags.NonPublic);

        WorldOutline source;

        public void Initialize(WorldOutline gameplayOutline)
        {
            source = gameplayOutline;
            GetComponent<Camera>().depthTextureMode |= DepthTextureMode.DepthNormals;
        }

        void OnRenderImage(RenderTexture image, RenderTexture destination)
        {
            if (source && source.isActiveAndEnabled &&
                RuntimeMaterialField?.GetValue(source) is Material material && material)
                Graphics.Blit(image, destination, material);
            else
                Graphics.Blit(image, destination);
        }
    }
}
