using HarmonyLib;
using Il2Cpp;

namespace SteamRailway.Patches
{
    /// When the game cannot save, the reason it gives and what the railway was doing are written to the log
    /// (a failed save at a region change has to be traced from reports).
    [HarmonyPatch(typeof(Panel_Confirmation), nameof(Panel_Confirmation.ShowSaveGameFailedSaveNotification))]
    internal static class SaveDiagnostics_FailedNotification
    {
        private static void Prefix(string debugInfo) =>
            SteamRailwayMod.Log.Warning($"The game reports a failed save: '{debugInfo}'. {RailwayManager.DescribeState()}\n{System.Environment.StackTrace}");
    }

    [HarmonyPatch(typeof(SaveGameSystem), nameof(SaveGameSystem.SaveGame))]
    internal static class SaveDiagnostics_SaveGame
    {
        private static void Prefix(string name, string sceneSaveName) => SteamRailwayMod.Log.Msg($"Saving '{name}' in {sceneSaveName}. {RailwayManager.DescribeState()}");

        private static System.Exception Finalizer(System.Exception __exception)
        {
            if (__exception != null) SteamRailwayMod.Log.Warning($"SaveGame threw: {__exception}");
            return __exception;
        }
    }

    [HarmonyPatch(typeof(GameManager), nameof(GameManager.LoadScene), new System.Type[] { typeof(string), typeof(string) })]
    internal static class SaveDiagnostics_LoadScene
    {
        private static void Prefix(string sceneName, string sceneSaveFilenameCurrent) => SteamRailwayMod.Log.Msg($"LoadScene {sceneName} (save {sceneSaveFilenameCurrent}). {RailwayManager.DescribeState()}");

        private static System.Exception Finalizer(System.Exception __exception)
        {
            if (__exception != null) SteamRailwayMod.Log.Warning($"LoadScene threw: {__exception}");
            return __exception;
        }
    }

    [HarmonyPatch(typeof(SaveGameSystem), nameof(SaveGameSystem.SaveCompletedInternal))]
    internal static class SaveDiagnostics_Completed
    {
        private static void Prefix(bool success)
        {
            if (!success) SteamRailwayMod.Log.Warning($"A save ended without success. {RailwayManager.DescribeState()}");
        }
    }
}
