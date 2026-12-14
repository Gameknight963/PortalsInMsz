using UnityEngine;
using Object = UnityEngine.Object;

public class PortalVisualCopy
{
    public GameObject Root { get; }
    public readonly List<Material> SourceSliceMaterials = new();
    public readonly List<Material> CopySliceMaterials = new();

    readonly Transform sourceRoot;
    readonly Dictionary<Transform, Transform> transforms = new();
    readonly List<(Renderer source, Renderer copy, SkinnedMeshRenderer skin, SkinnedMeshRenderer copySkin)> meshes = new();
    int lastFrame = -1;

    public PortalVisualCopy(Transform traveller, GameObject graphics)
    {
        sourceRoot = traveller;
        Root = new GameObject($"{graphics.name} portal visual");
        Root.transform.SetParent(traveller.parent, false);
        transforms.Add(traveller, Root.transform);

        foreach (Renderer source in graphics.GetComponentsInChildren<Renderer>(true))
        {
            Renderer copy;
            SkinnedMeshRenderer skin = source as SkinnedMeshRenderer;
            SkinnedMeshRenderer copySkin = null;
            if (skin != null && skin.sharedMesh != null)
            {
                copySkin = CopyTransform(source.transform).gameObject.AddComponent<SkinnedMeshRenderer>();
                Transform[] bones = skin.bones;
                for (int i = 0; i < bones.Length; i++)
                    if (bones[i]) bones[i] = CopyTransform(bones[i]);
                copySkin.bones = bones;
                if (skin.rootBone) copySkin.rootBone = CopyTransform(skin.rootBone);
                copySkin.sharedMesh = skin.sharedMesh;
                copySkin.localBounds = skin.localBounds;
                copySkin.quality = skin.quality;
                copySkin.updateWhenOffscreen = true;
                copy = copySkin;
            }
            else if (source is MeshRenderer && source.TryGetComponent<MeshFilter>(out MeshFilter filter))
            {
                GameObject node = CopyTransform(source.transform).gameObject;
                node.AddComponent<MeshFilter>().sharedMesh = filter.sharedMesh;
                copy = node.AddComponent<MeshRenderer>();
            }
            else continue;
            copy.enabled = false;
            copy.shadowCastingMode = source.shadowCastingMode;
            copy.receiveShadows = source.receiveShadows;
            copy.sortingLayerID = source.sortingLayerID;
            copy.sortingOrder = source.sortingOrder;
            Material[] materials = source.sharedMaterials;
            for (int i = 0; i < materials.Length; i++)
            {
                if (!materials[i] || !materials[i].HasProperty("sliceNormal")) continue;
                // The entrance and exit use different clipping planes.
                SourceSliceMaterials.Add(source.materials[i]);
                materials[i] = new Material(materials[i]);
                CopySliceMaterials.Add(materials[i]);
            }
            copy.sharedMaterials = materials;
            meshes.Add((source, copy, skin, copySkin));
        }
    }

    Transform CopyTransform(Transform source)
    {
        if (transforms.TryGetValue(source, out Transform copy)) return copy;
        Transform parent = CopyTransform(source.parent);
        copy = new GameObject(source.name).transform;
        copy.SetParent(parent, false);
        transforms.Add(source, copy);
        return copy;
    }

    public void Sync()
    {
        if (lastFrame == Time.frameCount) return;
        lastFrame = Time.frameCount;
        Root.transform.localScale = sourceRoot.localScale;
        foreach (KeyValuePair<Transform, Transform> pair in transforms)
        {
            if (!pair.Key || pair.Key == sourceRoot) continue;
            pair.Value.localPosition = pair.Key.localPosition;
            pair.Value.localRotation = pair.Key.localRotation;
            pair.Value.localScale = pair.Key.localScale;
        }
        foreach ((Renderer source, Renderer copy, SkinnedMeshRenderer skin, SkinnedMeshRenderer copySkin) in meshes)
        {
            copy.enabled = source && source.enabled && source.gameObject.activeInHierarchy && !source.forceRenderingOff;
            if (!copy.enabled) continue;
            copy.gameObject.layer = source.gameObject.layer;
            if (skin)
            {
                for (int i = 0; i < skin.sharedMesh.blendShapeCount; i++)
                    copySkin.SetBlendShapeWeight(i, skin.GetBlendShapeWeight(i));
            }
        }
    }

    public void Destroy()
    {
        foreach (Material material in CopySliceMaterials) Object.Destroy(material);
        Object.Destroy(Root);
    }
}
