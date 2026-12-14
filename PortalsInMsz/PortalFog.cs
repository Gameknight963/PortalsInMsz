using UnityEngine;

namespace PortalsInMsz
{
    public sealed class PortalFog : MonoBehaviour
    {
        Material fog;
        bool applyFog;

        public void RenderView(Camera camera, Matrix4x4 ordinary, Transform nestedScreen)
        {
            if (!RenderSettings.fog || RenderSettings.fogMode != FogMode.ExponentialSquared ||
                camera.projectionMatrix == ordinary)
            {
                camera.Render();
                return;
            }

            if (!fog) fog = new Material(Resources.PortalFog);
            fog.SetFloat("_Density", RenderSettings.fogDensity);
            fog.SetColor("_FogTint", RenderSettings.fogColor);
            fog.SetFloat("_Far", camera.farClipPlane);
            fog.SetVector("_ProjectionScale", new Vector4(ordinary.m00, ordinary.m11, ordinary.m02, ordinary.m12));
            fog.SetMatrix("_ViewToScreenBox", nestedScreen.worldToLocalMatrix * camera.cameraToWorldMatrix);
            applyFog = true;
            try
            {
                RenderSettings.fog = false;
                camera.Render();
            }
            finally
            {
                RenderSettings.fog = true;
                applyFog = false;
            }
        }

        [ImageEffectOpaque]
        void OnRenderImage(RenderTexture source, RenderTexture destination)
        {
            if (applyFog) Graphics.Blit(source, destination, fog);
            else Graphics.Blit(source, destination);
        }

        void OnDestroy()
        {
            if (fog) Destroy(fog);
        }
    }
}
