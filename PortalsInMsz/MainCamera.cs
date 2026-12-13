// Vendored from: 
// https://github.com/SebLague/Portals
// Licensed under the MIT license.

// Modified slightly to suit my needs.

using UnityEngine;

public class MainCamera : MonoBehaviour {

    Portal[] portals;

    void Awake() => RefreshPortals();

    public void RefreshPortals()
    {
        portals = FindObjectsOfType<Portal>();
    }

    void OnPreCull () {

        foreach (Portal portal in portals) {
            portal.HandleTravellers ();
        }
        for (int i = 0; i < portals.Length; i++) {
            portals[i].PrePortalRender ();
        }
        for (int i = 0; i < portals.Length; i++) {
            portals[i].Render ();
        }

        for (int i = 0; i < portals.Length; i++) {
            portals[i].PostPortalRender ();
        }

    }

}
