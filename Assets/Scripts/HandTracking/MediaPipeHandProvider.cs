using System.Collections.Generic;
using UnityEngine;

namespace VRHandGame
{
    /// <summary>
    /// Bridge between a MediaPipe Hands pipeline and the game.
    /// Install homuler/MediaPipeUnityPlugin, run its Hand Tracking graph on the WebCamTexture, and in the
    /// landmark callback call SubmitHand(...) once per detected hand every frame.
    /// This class has no hard dependency on the plugin, so the project compiles without it.
    /// </summary>
    public class MediaPipeHandProvider : MonoBehaviour, IHandTrackingProvider
    {
        [Tooltip("MediaPipe assumes a mirrored (selfie) image, so with a back camera its Left/Right labels are swapped.")]
        public bool swapHandedness = true;
        [Tooltip("Enable for the front camera, which is mirrored.")]
        public bool mirrorX = false;
        public float minConfidence = 0.5f;
        public float lostTimeout = 0.25f;

        struct Slot { public Vector3[] lm; public float conf, aspect, time; }
        readonly Slot[] slots = new Slot[2];

        /// <param name="labelIsRight">true if MediaPipe's classification label is "Right"</param>
        public void SubmitHand(bool labelIsRight, IList<Vector3> normalizedLandmarks, float score, float imageAspect)
        {
            if (normalizedLandmarks == null || normalizedLandmarks.Count < HandLandmark.Count || score < minConfidence) return;
            bool isRight = swapHandedness ? !labelIsRight : labelIsRight;
            int i = isRight ? 1 : 0;
            var arr = slots[i].lm ?? new Vector3[HandLandmark.Count];
            for (int k = 0; k < HandLandmark.Count; k++)
            {
                var p = normalizedLandmarks[k];
                if (mirrorX) p.x = 1f - p.x;
                arr[k] = p;
            }
            slots[i] = new Slot { lm = arr, conf = score, aspect = imageAspect, time = Time.unscaledTime };
        }

        public bool TryGetHand(Handedness hand, out HandFrame frame)
        {
            var s = slots[(int)hand];
            if (s.lm == null || Time.unscaledTime - s.time > lostTimeout) { frame = default; return false; }
            frame = new HandFrame { Landmarks = s.lm, Confidence = s.conf, ImageAspect = s.aspect };
            return true;
        }
    }
}
