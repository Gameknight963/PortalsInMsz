// Vendored from: 
// https://github.com/SebLague/Portals
// Licensed under the MIT license.

// Modified slightly to suit my needs.

using System.Collections.Generic;
using UnityEngine;

public class PortalTraveller : MonoBehaviour {

    public GameObject graphicsObject;
    public GameObject graphicsClone { get; set; }
    public Vector3 previousPortalSample { get; set; }
    public virtual Vector3 CrossingPosition(Camera playerCamera) => transform.position;

    public Material[] originalMaterials { get; set; }
    public Material[] cloneMaterials { get; set; }

    public virtual void Teleport (Transform fromPortal, Transform toPortal, Vector3 pos, Quaternion rot) {
        transform.position = pos;
        transform.rotation = rot;
    }

    PortalVisualCopy visualCopy;

    public virtual void EnterPortalThreshold () {
        if (visualCopy == null) {
            visualCopy = new PortalVisualCopy(transform, graphicsObject);
            graphicsClone = visualCopy.Root;
            originalMaterials = visualCopy.SourceSliceMaterials.ToArray();
            cloneMaterials = visualCopy.CopySliceMaterials.ToArray();
        }
        graphicsClone.SetActive(true);
    }

    public void SyncVisualCopy() => visualCopy.Sync();

    void OnDestroy() => visualCopy?.Destroy();
    // Called once no longer touching portal (excluding when teleporting)
    public virtual void ExitPortalThreshold () {
        graphicsClone.SetActive (false);
        // Disable slicing
        for (int i = 0; i < originalMaterials.Length; i++) {
            originalMaterials[i].SetVector ("sliceNormal", Vector3.zero);
        }
    }

    public void SetSliceOffsetDst (float dst, bool clone) {
        for (int i = 0; i < originalMaterials.Length; i++) {
            if (clone) {
                cloneMaterials[i].SetFloat ("sliceOffsetDst", dst);
            } else {
                originalMaterials[i].SetFloat ("sliceOffsetDst", dst);
            }

        }
    }

}
