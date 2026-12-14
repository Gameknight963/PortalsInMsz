using MelonLoader;
using System.Drawing;
using UnityEngine;

[assembly: MelonInfo(typeof(PortalsInMsz.Core), "PortalsInMsz", "1.0.0", "gameknight963", null)]
//[assembly: MelonGame("Voidway Games", "MiSide Zero")]

namespace PortalsInMsz
{
    public class Core : MelonMod
    {
        MainCamera gameplayCamera;
        public static GameObject Kiri;

        void CreatePortalPair(Pose a, Pose b, Vector2 size)
        {
            Portal first = BuildPortal("Portal A", a, size);
            Portal second = BuildPortal("Portal B", b, size);

            first.linkedPortal = second;
            second.linkedPortal = first;

            first.gameObject.SetActive(true);
            second.gameObject.SetActive(true);
            gameplayCamera.RefreshPortals();
        }

        Portal BuildPortal(string portalName, Pose pose, Vector2 size)
        {
            GameObject root = new(portalName);
            root.SetActive(false);
            root.transform.SetPositionAndRotation(pose.position, pose.rotation);

            Rigidbody body = root.AddComponent<Rigidbody>();
            body.isKinematic = true;
            body.useGravity = false;

            BoxCollider trigger = root.AddComponent<BoxCollider>();
            trigger.isTrigger = true;
            trigger.size = new Vector3(size.x, size.y, 1f);

            GameObject screen = GameObject.CreatePrimitive(PrimitiveType.Cube);
            screen.name = "Screen";
            screen.transform.SetParent(root.transform, false);
            screen.transform.localScale = new Vector3(size.x, size.y, 0.05f);
            BoxCollider screenCollider = screen.GetComponent<BoxCollider>();
            screenCollider.enabled = false;
            GameObject.Destroy(screenCollider);

            MeshRenderer renderer = screen.GetComponent<MeshRenderer>();
            renderer.sharedMaterial = new Material(Resources.Portal);

            GameObject cameraObject = new("Portal Camera");
            cameraObject.transform.SetParent(root.transform, false);
            cameraObject.AddComponent<Camera>().enabled = false;
            cameraObject.AddComponent<PortalWorldOutline>().Initialize(gameplayCamera.GetComponent<WorldOutline>());

            Portal portal = root.AddComponent<Portal>();
            portal.screen = renderer;
            return portal;
        }

        public override void OnInitializeMelon()
        {
            //
        }

        public override void OnSceneWasLoaded(int buildIndex, string sceneName)
        {
            if (sceneName != "Version 1.9 POST") return;
            gameplayCamera = Camera.main.gameObject.AddComponent<MainCamera>();
            Kiri = GameObject.Find("Player/Kiri");
            Kiri.AddComponent<KiriPortalTraveller>().graphicsObject = Kiri;
            CreatePortalPair(
                new Pose(new Vector3(-1, 1.5f, -2), Quaternion.identity),
                new Pose(new Vector3(8, 1.5f, -1.5f), Quaternion.Euler(0, 90, 0)),
                new Vector2(2, 3));
        }
    }
}
