using UnityEngine;
using Object = UnityEngine.Object;

public class PortalVisualCopy
{
    public GameObject Root { get; }
    public readonly List<Material> SourceSliceMaterials = new();
    public readonly List<Material> CopySliceMaterials = new();

    readonly Transform sourceRoot;
    readonly Dictionary<Transform, Transform> transforms = new();
    readonly List<(Renderer source, MeshRenderer copy, SkinnedMeshRenderer skin, Mesh baked)> meshes = new();
    int lastFrame = -1;

    public PortalVisualCopy(Transform traveller, GameObject graphics)
    {
        sourceRoot = traveller;
        Root = new GameObject($"{graphics.name} portal visual");
        Root.transform.SetParent(traveller.parent, false);
        transforms.Add(traveller, Root.transform);

        foreach (Renderer source in graphics.GetComponentsInChildren<Renderer>(true))
        {
            Mesh mesh;
            SkinnedMeshRenderer skin = source as SkinnedMeshRenderer;
            if (skin != null && skin.sharedMesh != null)
            {
                mesh = new Mesh { name = $"{skin.sharedMesh.name} portal pose" };
                mesh.MarkDynamic();
            }
            else if (source is MeshRenderer && 
                source.TryGetComponent<MeshFilter>(out MeshFilter filter))
            {
                mesh = filter.sharedMesh;
            }
            else continue;

            GameObject node = CopyTransform(source.transform).gameObject;
            node.AddComponent<MeshFilter>().sharedMesh = mesh;
            MeshRenderer copy = node.AddComponent<MeshRenderer>();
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
            meshes.Add((source, copy, skin, skin != null ? mesh : null));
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
        foreach ((Renderer source, MeshRenderer copy, SkinnedMeshRenderer skin, Mesh baked) in meshes)
        {
            copy.enabled = source && source.enabled && source.gameObject.activeInHierarchy && !source.forceRenderingOff;
            if (!copy.enabled) continue;
            copy.gameObject.layer = source.gameObject.layer;
            if (skin) skin.BakeMesh(baked, false);
        }
    }

    public void Destroy()
    {
        foreach ((Renderer source, MeshRenderer copy, SkinnedMeshRenderer skin, Mesh baked) entry in meshes)
            if (entry.baked) Object.Destroy(entry.baked);
        foreach (Material material in CopySliceMaterials) Object.Destroy(material);
        Object.Destroy(Root);
    }
}
