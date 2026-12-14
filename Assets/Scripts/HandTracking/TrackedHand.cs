using UnityEngine;

namespace VRHandGame
{
    /// <summary>One tracked hand: maps landmarks into world space, smooths, detects pinch, drives the 3D model and grabbing.</summary>
    public class TrackedHand : MonoBehaviour
    {
        public Handedness side;
        public HandModel model;
        public GrabAnchor anchor;

        public bool IsTracked { get; private set; }
        public bool IsPinching { get; private set; }
        public float PinchStrength { get; private set; }
        public Vector3 PinchPoint { get; private set; }
        public Vector3 PalmPosition { get; private set; }
        public Quaternion PalmRotation { get; private set; } = Quaternion.identity;
        public readonly Vector3[] Joints = new Vector3[HandLandmark.Count];

        /// <summary>Set by the manager: gamepad grab trigger forcing a grab on this hand.</summary>
        public bool ExternalGrab { get; set; }

        readonly Vector3[] smoothed = new Vector3[HandLandmark.Count];
        bool hasSmoothed, wasGrabbing;

        public void Tick(bool has, HandFrame f, HandTrackingManager m, GameSettings s)
        {
            if (!has)
            {
                IsTracked = false; IsPinching = false; hasSmoothed = false; wasGrabbing = false;
                anchor.Release();
                model.SetVisible(false);
                return;
            }
            IsTracked = true;

            // 1) smooth in image space (frame-rate independent)
            float a = 1f - Mathf.Pow(Mathf.Clamp(s.handSmoothing, 0f, 0.95f), Time.deltaTime * 60f);
            for (int i = 0; i < HandLandmark.Count; i++)
                smoothed[i] = hasSmoothed ? Vector3.Lerp(smoothed[i], f.Landmarks[i], a) : f.Landmarks[i];
            hasSmoothed = true;

            // 2) image space -> camera space. Distance is estimated from apparent hand size (wrist -> middle MCP).
            float aspect = f.ImageAspect > 0.1f ? f.ImageAspect : 16f / 9f;
            float tanH = Mathf.Tan(m.cameraHFovDeg * 0.5f * Mathf.Deg2Rad);
            float dx = smoothed[0].x - smoothed[9].x;
            float dy = (smoothed[0].y - smoothed[9].y) / aspect;
            float size = Mathf.Max(0.02f, Mathf.Sqrt(dx * dx + dy * dy));
            float dist = Mathf.Clamp(m.realHandSize / (size * 2f * tanH), m.minDistance, m.maxDistance);
            float widthAtDist = 2f * dist * tanH;

            for (int i = 0; i < HandLandmark.Count; i++)
            {
                var n = smoothed[i];
                var local = new Vector3((n.x - 0.5f) * widthAtDist,
                                        (0.5f - n.y) * widthAtDist / aspect,
                                        dist + n.z * widthAtDist);
                Joints[i] = m.head.TransformPoint(local * s.handScale);
            }

            // 3) derived values
            PinchPoint = (Joints[HandLandmark.ThumbTip] + Joints[HandLandmark.IndexTip]) * 0.5f;
            PalmPosition = (Joints[0] + Joints[5] + Joints[9] + Joints[13] + Joints[17]) * 0.2f;
            Vector3 fwd = (Joints[9] - Joints[0]).normalized;
            Vector3 sideV = Joints[17] - Joints[5];
            Vector3 up = Vector3.Cross(fwd, sideV);
            if (up.sqrMagnitude > 1e-8f && fwd.sqrMagnitude > 1e-8f)
                PalmRotation = Quaternion.LookRotation(fwd, up.normalized);

            float handSize = Mathf.Max(0.001f, Vector3.Distance(Joints[0], Joints[9]));
            float ratio = Vector3.Distance(Joints[HandLandmark.ThumbTip], Joints[HandLandmark.IndexTip]) / handSize;
            PinchStrength = Mathf.Clamp01(1f - ratio / (s.pinchThreshold * 2.5f));
            IsPinching = IsPinching ? ratio < s.pinchThreshold * 1.5f : ratio < s.pinchThreshold; // hysteresis

            // 4) model
            if (s.showHands) model.Pose(Joints, PinchStrength, s.handScale);
            else model.SetVisible(false);

            // 5) grabbing
            anchor.SetTarget(PinchPoint, PalmRotation);
            bool grabbing = IsPinching || ExternalGrab;
            if (grabbing && !wasGrabbing) anchor.TryGrab(PinchPoint, m.grabRadius * (ExternalGrab && !IsPinching ? 1.5f : 1f));
            else if (!grabbing && wasGrabbing) anchor.Release();
            wasGrabbing = grabbing;
        }
    }
}
