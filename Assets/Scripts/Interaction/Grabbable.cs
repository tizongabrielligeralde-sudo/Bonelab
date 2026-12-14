using UnityEngine;

namespace VRHandGame
{
    /// <summary>Put on any object with a Rigidbody + Collider to make it grabbable by hands / gaze.</summary>
    [RequireComponent(typeof(Rigidbody))]
    public class Grabbable : MonoBehaviour
    {
        [Header("Joint drive (physics hold)")]
        public float positionSpring = 4000f;
        public float positionDamper = 200f;
        [Tooltip("0 = object dangles freely from the grab point. Higher = follows hand rotation.")]
        public float rotationSpring = 60f;
        public float rotationDamper = 6f;

        public GrabAnchor Holder { get; set; }
        public Rigidbody Body { get; private set; }

        RigidbodyInterpolation prevInterp;
        CollisionDetectionMode prevCollision;

        void Awake() { Body = GetComponent<Rigidbody>(); }

        public void OnGrabbed()
        {
            prevInterp = Body.interpolation; prevCollision = Body.collisionDetectionMode;
            Body.interpolation = RigidbodyInterpolation.Interpolate;
            Body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            Body.WakeUp();
        }

        public void OnReleased()
        {
            Body.interpolation = prevInterp;
            Body.collisionDetectionMode = prevCollision;
            Body.WakeUp();
        }
    }
}
