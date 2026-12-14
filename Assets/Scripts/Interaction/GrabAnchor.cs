using UnityEngine;

namespace VRHandGame
{
    /// <summary>
    /// A kinematic rigidbody that follows a hand (or gaze point). Grabbing connects the object to it with a
    /// ConfigurableJoint, so held objects stay physical: they collide, have weight and can be thrown.
    /// </summary>
    public class GrabAnchor : MonoBehaviour
    {
        Rigidbody body;
        Vector3 targetPos;
        Quaternion targetRot = Quaternion.identity;
        ConfigurableJoint joint;
        static readonly Collider[] buffer = new Collider[24];

        public Grabbable Held { get; private set; }
        public bool IsHolding => Held != null;

        void Awake()
        {
            body = gameObject.AddComponent<Rigidbody>();
            body.isKinematic = true;
        }

        public void SetTarget(Vector3 pos, Quaternion rot) { targetPos = pos; targetRot = rot; }

        void FixedUpdate()
        {
            body.MovePosition(targetPos);
            body.MoveRotation(targetRot);
        }

        public bool TryGrab(Vector3 point, float radius)
        {
            if (IsHolding) return false;
            int n = Physics.OverlapSphereNonAlloc(point, radius, buffer, ~0, QueryTriggerInteraction.Ignore);
            Grabbable best = null; float bestDist = float.MaxValue;
            for (int i = 0; i < n; i++)
            {
                var g = buffer[i].GetComponentInParent<Grabbable>();
                if (g == null) continue;
                float d = Vector3.Distance(buffer[i].ClosestPoint(point), point);
                if (d < bestDist) { bestDist = d; best = g; }
            }
            return best != null && Grab(best, point);
        }

        public bool Grab(Grabbable g, Vector3 point)
        {
            if (IsHolding) return false;
            if (g.Holder != null) g.Holder.Release();

            // Snap the kinematic body to the target first so joint frames are computed correctly.
            transform.SetPositionAndRotation(targetPos, targetRot);
            body.position = targetPos; body.rotation = targetRot;

            joint = g.gameObject.AddComponent<ConfigurableJoint>();
            joint.autoConfigureConnectedAnchor = false;
            joint.connectedBody = body;
            joint.anchor = g.transform.InverseTransformPoint(point);
            joint.connectedAnchor = transform.InverseTransformPoint(point);
            joint.enablePreprocessing = false;
            joint.xMotion = joint.yMotion = joint.zMotion = ConfigurableJointMotion.Free;
            joint.angularXMotion = joint.angularYMotion = joint.angularZMotion = ConfigurableJointMotion.Free;

            var pos = new JointDrive { positionSpring = g.positionSpring, positionDamper = g.positionDamper, maximumForce = float.MaxValue };
            joint.xDrive = joint.yDrive = joint.zDrive = pos;
            joint.rotationDriveMode = RotationDriveMode.Slerp;
            joint.slerpDrive = new JointDrive { positionSpring = g.rotationSpring, positionDamper = g.rotationDamper, maximumForce = float.MaxValue };

            Held = g;
            g.Holder = this;
            g.OnGrabbed();
            return true;
        }

        public void Release()
        {
            if (!IsHolding) return;
            if (joint != null) Destroy(joint);
            Held.Holder = null;
            Held.OnReleased();
            Held = null;
            joint = null;
        }

        void OnDestroy() { if (IsHolding) Release(); }
    }
}
