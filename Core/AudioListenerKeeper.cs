using Il2Cpp;
using UnityEngine;

namespace SteamRailway
{
    /// The game's cameras carry no audio listener and a region may leave one at the world's origin (Transfer Pass), which
    /// silences the mod's sounds. A listener is kept on the camera; those far from it are switched off.
    internal static class AudioListenerKeeper
    {
        const float CheckIntervalInSeconds = 2f;
        const float NearCameraInMeters = 3f;
        const string ListenerObjectName = "SR_AudioListener";

        static float s_NextCheck;
        static GameObject s_Own;
        static AudioListener s_OwnListener;

        /// Called every frame; it works every couple of seconds only.
        public static void Maintain()
        {
            if (Time.time < s_NextCheck) return;
            s_NextCheck = Time.time + CheckIntervalInSeconds;
            var camera = GameManager.GetVpFPSCamera();
            if (camera == null) return;
            var cameraTransform = camera.transform;
            if (s_Own == null || s_OwnListener == null || s_Own.transform.parent != cameraTransform)
            {
                s_Own = new GameObject(ListenerObjectName);
                s_Own.transform.SetParent(cameraTransform, false);
                s_OwnListener = s_Own.AddComponent<AudioListener>();
            }
            bool otherNearby = false;
            foreach (var listener in Object.FindObjectsOfType<AudioListener>())
            {
                if (listener == null || listener == s_OwnListener) continue;
                if ((listener.transform.position - cameraTransform.position).sqrMagnitude <= NearCameraInMeters * NearCameraInMeters) { if (listener.enabled) otherNearby = true; continue; }
                if (listener.enabled) { listener.enabled = false; SteamRailwayMod.Debug($"Audio listener on {listener.gameObject.name} is far from the camera: switched off."); }
            }
            s_OwnListener.enabled = !otherNearby;
        }
    }
}
