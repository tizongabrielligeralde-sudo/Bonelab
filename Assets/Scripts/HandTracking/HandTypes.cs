using UnityEngine;

namespace VRHandGame
{
    public enum Handedness { Left = 0, Right = 1 }

    /// <summary>MediaPipe Hands 21-landmark indices.</summary>
    public static class HandLandmark
    {
        public const int Count = 21;
        public const int Wrist = 0;
        public const int ThumbCmc = 1, ThumbMcp = 2, ThumbIp = 3, ThumbTip = 4;
        public const int IndexMcp = 5, IndexPip = 6, IndexDip = 7, IndexTip = 8;
        public const int MiddleMcp = 9, MiddlePip = 10, MiddleDip = 11, MiddleTip = 12;
        public const int RingMcp = 13, RingPip = 14, RingDip = 15, RingTip = 16;
        public const int PinkyMcp = 17, PinkyPip = 18, PinkyDip = 19, PinkyTip = 20;

        public static readonly int[,] Bones =
        {
            {0,1},{1,2},{2,3},{3,4},
            {0,5},{5,6},{6,7},{7,8},
            {9,10},{10,11},{11,12},
            {13,14},{14,15},{15,16},
            {0,17},{17,18},{18,19},{19,20},
            {5,9},{9,13},{13,17}
        };

        /// <summary>Outline of the palm, in order.</summary>
        public static readonly int[] PalmLoop = { 0, 1, 5, 9, 13, 17 };
    }

    /// <summary>
    /// One frame of tracking. Landmarks are MediaPipe-style normalized image coords:
    /// x,y in [0,1] (origin top-left), z = relative depth (smaller = closer), same scale as x.
    /// </summary>
    public struct HandFrame
    {
        public Vector3[] Landmarks;
        public float Confidence;
        public float ImageAspect; // width / height of the camera image
    }

    public interface IHandTrackingProvider
    {
        bool TryGetHand(Handedness hand, out HandFrame frame);
    }
}
