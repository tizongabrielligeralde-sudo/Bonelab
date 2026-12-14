using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace VRHandGame.Editor
{
    public static class ProjectSetup
    {
        [MenuItem("VR Hand Game/Configure Project For Mobile VR")]
        public static void Configure()
        {
            PlayerSettings.productName = "VR Hand Game";
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;

            // Android
            PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.example.vrhandgame");
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
            PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.Android, false);
            PlayerSettings.SetGraphicsAPIs(BuildTarget.Android, new[] { GraphicsDeviceType.OpenGLES3 });

            // iOS
            PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.iOS, "com.example.vrhandgame");
            PlayerSettings.iOS.cameraUsageDescription = "The camera is used to track your hands.";
            PlayerSettings.iOS.targetOSVersionString = "14.0";

            // Switch to the new Input System backend (needs an editor restart)
            try
            {
                var asset = AssetDatabase.LoadMainAssetAtPath("ProjectSettings/ProjectSettings.asset");
                var so = new SerializedObject(asset);
                var prop = so.FindProperty("activeInputHandler");
                if (prop != null && prop.intValue != 1)
                {
                    prop.intValue = 1;
                    so.ApplyModifiedPropertiesWithoutUndo();
                    Debug.Log("Active Input Handling set to 'Input System Package (New)'. Please restart the Unity editor.");
                }
            }
            catch (System.Exception e) { Debug.LogWarning("Could not set input handler automatically: " + e.Message); }

            AssetDatabase.SaveAssets();
            Debug.Log("VR Hand Game: project configured. Remaining manual step: Project Settings > XR Plug-in Management > enable 'Cardboard XR Plugin' (Android + iOS tabs) and untick 'Initialize XR on Startup'.");
        }
    }
}
