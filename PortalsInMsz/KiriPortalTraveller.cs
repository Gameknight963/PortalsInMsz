using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using System.Reflection;
using MelonLoader;

namespace PortalsInMsz
{
    //[RequireComponent(typeof(kiriLook))]
    public class KiriPortalTraveller : PortalTraveller
    {
        FieldInfo iBodyRotationYField;
        FieldInfo quatBodyBaseRotationField;
        kiriLook look;

        public override Vector3 CrossingPosition(Camera playerCamera) => playerCamera.transform.position;

        void Awake()
        {
            iBodyRotationYField = typeof(kiriLook).GetField("bodyRotationY", BindingFlags.NonPublic | BindingFlags.Instance);
            quatBodyBaseRotationField = typeof(kiriLook).GetField("bodyBaseRotation", BindingFlags.Instance | BindingFlags.NonPublic);
            look = Core.Kiri.GetComponentInChildren<kiriLook>();
        }

        public override void Teleport(Transform fromPortal, Transform toPortal, Vector3 pos, Quaternion rot)
        {
            Quaternion baseLocalRotation = (Quaternion)quatBodyBaseRotationField.GetValue(look);
            Quaternion baseWorldRotation = look.body.parent.rotation * baseLocalRotation;
            Vector3 localForward = Quaternion.Inverse(baseWorldRotation) * (rot * Vector3.forward);
            float yaw = Mathf.Atan2(localForward.x, localForward.z) * Mathf.Rad2Deg;
            iBodyRotationYField.SetValue(look, yaw);
            transform.SetPositionAndRotation(pos, baseWorldRotation * Quaternion.Euler(0f, yaw, 0f));
        }
    }
}
