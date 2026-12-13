using ResourceLoader.Core;
using UnityEngine.Video;

namespace PortalsInMsz.Loaders
{
    public class VideoClipLoader : IResourceLoader<VideoClip>
    {
        public VideoClip Load(string fullPath)
        {
            return RuntimeBundles.VideoClips.Create(File.ReadAllBytes(fullPath));
        }
    }
}
