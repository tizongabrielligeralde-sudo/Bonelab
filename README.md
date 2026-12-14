# VR Hand Game (Unity, mobile)

Bonelab-inspired mobile VR starter: stereo VR (Google Cardboard), gyro head tracking, camera hand tracking with a procedural 3D hand, physics grabbing, gamepad locomotion (PS4 / PS5 / Joy-Con) and an in-VR settings menu.

Status: starter scaffold, written without a Unity compiler. Expect a small compile error or two on first open.

## Quick start
1. Install Unity 2022.3 LTS with Android and/or iOS build support.
2. Unity Hub -> Add project from disk -> select the project folder.
3. Menu "VR Hand Game -> Configure Project For Mobile VR", then restart the editor.
4. Project Settings -> XR Plug-in Management: enable Cardboard XR Plugin (Android + iOS), untick "Initialize XR on Startup".
5. Open any scene and press Play.

## Editor test controls
WASD move, Q/E turn, right mouse look, Space jump, G grab, Tab menu, R recenter. Mock hands: F / H pinch.

## Hand tracking
MediaPipeHandProvider is a bridge: install homuler/MediaPipeUnityPlugin and call provider.SubmitHand(...) from its landmark callback.

## Controllers
Start = settings, left stick move, right stick turn, South jump, R2/ZR grab (remappable), Select recenter.
