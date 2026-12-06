using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using Il2Cpp;

namespace SteamRailway.Patches
{
    /// The calls a region change goes through on the way to the save are written to the log, with the exception that
    /// ends one: a failed save at a region change (rare, not reproduced) has to be traced from players' logs.
    [HarmonyPatch]
    internal static class SaveTrace
    {
        static readonly string[] LoadSceneMethods = { "Activate", "CompleteActivate", "LoadLevelWhenFadeOutComplete", "PerformSceneLoad", "PrepareTrainTransition", "HandleTrainTransition" };
        static readonly string[] SaveGameSystemMethods = { "WaitForAsyncSave", "EnqueueAsyncSave", "OnSaveCompleted", "PrepareSaveData", "SaveGeneralData" };
        static readonly string[] GameManagerMethods = { "LoadSceneWithLoadingScreen", "LoadSceneAsynchronously" };

        private static IEnumerable<MethodBase> TargetMethods()
        {
            var methods = new List<MethodBase>();
            AddNamed(methods, typeof(LoadScene), LoadSceneMethods);
            AddNamed(methods, typeof(SaveGameSystem), SaveGameSystemMethods);
            AddNamed(methods, typeof(GameManager), GameManagerMethods);
            return methods;
        }

        static void AddNamed(List<MethodBase> methods, System.Type type, string[] names) =>
            methods.AddRange(type.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly)
                .Where(method => names.Contains(method.Name) && !method.IsAbstract));

        private static void Prefix(MethodBase __originalMethod) =>
            SteamRailwayMod.Log.Msg($"> {__originalMethod.DeclaringType.Name}.{__originalMethod.Name} ({RailwayManager.DescribeState()})");

        private static System.Exception Finalizer(MethodBase __originalMethod, System.Exception __exception)
        {
            if (__exception != null) SteamRailwayMod.Log.Warning($"{__originalMethod.DeclaringType.Name}.{__originalMethod.Name} threw: {__exception}");
            return __exception;
        }
    }
}
