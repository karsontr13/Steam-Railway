using System.Collections.Generic;
using HarmonyLib;
using Il2Cpp;
using UnityEngine;

namespace SteamRailway.Patches
{
    /// The cupboard is saved with the train; in the region's save too, its contents ended up in the lost-and-found box.
    /// It is left out of the region's container save.
    [HarmonyPatch(typeof(ContainerManager), nameof(ContainerManager.Serialize))]
    internal static class ContainerManager_Serialize
    {
        private static void Prefix(out List<Container> __state) => __state = CabContainers.HideFromRegionSave();
        private static void Postfix(List<Container> __state) => CabContainers.Unhide(__state);
    }

    internal static class CabContainers
    {
        static bool IsTrainContainer(Container container)
        {
            for (var node = container != null ? container.transform : null; node != null; node = node.parent)
                if (node.name.StartsWith(TrainBuilder.NamePrefix, System.StringComparison.Ordinal)) return true;
            return false;
        }

        public static List<Container> HideFromRegionSave()
        {
            var hidden = new List<Container>();
            var containers = ContainerManager.m_Containers;
            if (containers == null) return hidden;
            for (int index = containers.Count - 1; index >= 0; index--)
            {
                var container = containers[index];
                if (!IsTrainContainer(container)) continue;
                hidden.Add(container);
                containers.RemoveAt(index);
            }
            return hidden;
        }

        public static void Unhide(List<Container> hidden)
        {
            if (hidden == null || hidden.Count == 0) return;
            var containers = ContainerManager.m_Containers;
            if (containers == null) return;
            foreach (var container in hidden) if (container != null) containers.Add(container);
        }
    }
}
