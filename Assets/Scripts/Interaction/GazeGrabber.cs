using UnityEngine;

namespace VRHandGame
{
    /// <summary>
    /// Fallback grab for gamepad-only play: look at an object, hold the grab button to pick it up.
    /// Only active when the dominant hand is not being tracked.
    /// </summary>
    public class GazeGrabber : MonoBehaviour
    {
        public GamepadInput input;
        public Transform head;
        public HandTrackingManager hands;
        public float maxDistance = 3f;

        GrabAnchor anchor;
        float holdDistance;

        void Start()
        {
            anchor = new GameObject("GazeAnchor").AddComponent<GrabAnchor>();
        }

        void Update()
        {
            if (SettingsMenu.IsOpen) { anchor.Release(); return; }
            bool handActive = hands != null && hands.Dominant != null && hands.Dominant.IsTracked;
            if (handActive) { anchor.Release(); return; }

            Vector3 gazePoint = head.position + head.forward * holdDistance;
            anchor.SetTarget(gazePoint, head.rotation);

            if (input.GrabPressed && Physics.Raycast(head.position, head.forward, out var hit, maxDistance, ~0, QueryTriggerInteraction.Ignore))
            {
                var g = hit.collider.GetComponentInParent<Grabbable>();
                if (g != null)
                {
                    holdDistance = hit.distance;
                    anchor.SetTarget(hit.point, head.rotation);
                    anchor.Grab(g, hit.point);
                }
            }
            if (input.GrabReleased || !input.GrabHeld) anchor.Release();
        }
    }
}
