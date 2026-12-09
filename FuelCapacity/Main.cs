using Ccc;
using Harmony12;
using InquireRecipeNs;
using Pathea;
using Pathea.AudioNs;
using Pathea.CameraSystemNs;
using Pathea.Conversations;
using Pathea.GameFlagNs;
using Pathea.ItemSystem;
using Pathea.MessageSystem;
using Pathea.ModuleNs;
using Pathea.OptionNs;
using Pathea.ScenarioNs;
using Pathea.UISystemNs;
using Pathea.UISystemNs.CustomActor;
using PatheaScriptExt;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityModManagerNet;

namespace FuelCapacity
{
    public static class Main
    {
        public static bool enabled;
        private static bool isDebug = true;
        private static int halfWidth = 50;

        public static void Dbgl(string str = "", bool pref = true)
        {
            if (isDebug)
                context.Logger.Log(str);
        }

        private static UnityModManager.ModEntry context;

        public static Settings settings { get; private set; }

        private static void Load(UnityModManager.ModEntry modEntry)
        {
            context = modEntry;
            settings = Settings.Load<Settings>(modEntry);

            modEntry.OnToggle = OnToggle;
            modEntry.OnGUI = OnGUI;
            modEntry.OnSaveGUI = OnSaveGUI;
            var harmony = HarmonyInstance.Create(modEntry.Info.Id);
            harmony.PatchAll(Assembly.GetExecutingAssembly());

        }


        private static void OnSaveGUI(UnityModManager.ModEntry modEntry)
        {
            settings.Save(modEntry);
        }

        private static void OnGUI(UnityModManager.ModEntry modEntry)
        {
            GUILayout.Label($"Capacity Multiplier: {settings.CapacityMultiplier:F1}", new GUILayoutOption[0]);
            var capTemp = GUILayout.TextField(settings.CapacityMultiplier.ToString(), new GUILayoutOption[0]);
            if(float.TryParse(capTemp, out float cap))
            {
                settings.CapacityMultiplier = cap;
            }
        }


        // Called when the mod is turned to on/off.
        static bool OnToggle(UnityModManager.ModEntry modEntry, bool value /* active or inactive */)
        {
            enabled = value; 
            return true; // Permit or not.
        }


        [HarmonyPatch(typeof(AutoMachineData), nameof(AutoMachineData.MaxFuel))]
        [HarmonyPatch(MethodType.Getter)]
        static class AutoMachineData_MaxFuel_Patch
        {
            static void Postfix(ref int __result)
            {
                if (!enabled)
                    return;
                __result = Mathf.RoundToInt(__result * settings.CapacityMultiplier);
            }
        }

    }
}