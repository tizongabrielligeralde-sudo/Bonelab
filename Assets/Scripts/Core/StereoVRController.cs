using System.Collections;
using UnityEngine;
using UnityEngine.XR.Management;

namespace VRHandGame
{
    /// <summary>
    /// Starts/stops XR (Google Cardboard loader) at runtime so stereo VR can be toggled in settings.
    /// Requires: XR Plug-in Management -> Cardboard XR Plugin enabled, and "Initialize XR on Startup" OFF.
    /// </summary>
    public class StereoVRController : MonoBehaviour
    {
        bool running;

        void Start()
        {
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
            Screen.orientation = ScreenOrientation.LandscapeLeft;
            SettingsManager.Changed += Apply;
            Apply();
        }

        void OnDestroy()
        {
            SettingsManager.Changed -= Apply;
            StopXR();
        }

        void Apply()
        {
            bool want = SettingsManager.Current.stereoVR;
            if (want && !running) StartCoroutine(StartXR());
            else if (!want && running) StopXR();
        }

        IEnumerator StartXR()
        {
            var mgr = XRGeneralSettings.Instance != null ? XRGeneralSettings.Instance.Manager : null;
            if (mgr == null) { Debug.Log("No XR Manager (editor or XR not configured) - running mono."); yield break; }
            if (!mgr.isInitializationComplete) yield return mgr.InitializeLoader();
            if (mgr.activeLoader == null) { Debug.LogWarning("XR loader failed to initialize."); yield break; }
            mgr.StartSubsystems();
            running = true;
        }

        void StopXR()
        {
            var mgr = XRGeneralSettings.Instance != null ? XRGeneralSettings.Instance.Manager : null;
            if (mgr != null && mgr.isInitializationComplete) { mgr.StopSubsystems(); mgr.DeinitializeLoader(); }
            running = false;
        }
    }
}
