using Ccc;
using Harmony12;
using InquireRecipeNs;
using Pathea;
using Pathea.AudioNs;
using Pathea.CameraSystemNs;
using Pathea.Conversations;
using Pathea.GameFlagNs;
using Pathea.HomeNs;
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

namespace RecoveryMachineTweaks
{
    public static class Main
    {
        public static bool enabled;
        private static bool isDebug = true;
        public static void Dbgl(string str = "", bool pref = true)
        {
            if (isDebug)
                Debug.Log((pref ? "[RecoveryMachineTweaks] " : "") + str);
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
            settings.alwaysInstantRecovery = GUILayout.Toggle(settings.alwaysInstantRecovery, "Always Instant Recovery ");
            settings.alwaysTakeFromContainers = GUILayout.Toggle(settings.alwaysTakeFromContainers, "Always Take From Containers");

        }


        // Called when the mod is turned to on/off.
        static bool OnToggle(UnityModManager.ModEntry modEntry, bool value /* active or inactive */)
        {
            enabled = value; 
            return true; // Permit or not.
        }


        [HarmonyPatch(typeof(FixMachineMenuCtr), "GetItemCount")]
        static class FixMachineMenuCtr_GetItemCount_Patch
        {
            static bool Prefix(int itemId, ref int __result)
            {
                if (!enabled || !settings.alwaysTakeFromContainers)
                    return true;
                __result = ItemPackage.GetItemCount(itemId, true);
                return false;
            }
        }

        [HarmonyPatch(typeof(FixMachineMenuCtr), "FreshBtnState")]
        static class FixMachineMenuCtr_FreshBtnState_Patch
        {
            static void Prefix(ref bool ___isPlayer, ref bool __state)
            {
                if (!enabled || !settings.alwaysInstantRecovery)
                    return;
                __state = ___isPlayer;
                ___isPlayer = false;
            }
            static void Postfix(bool ___isPlayer, ref bool __state)
            {
                if (!enabled || !settings.alwaysInstantRecovery)
                    return;
                ___isPlayer = __state;
            }
        }

        [HarmonyPatch(typeof(FixMachineMenuCtr), "SetItemInfo")]
        static class FixMachineMenuCtr_SetItemInfo_Patch
        {
            static void Prefix(ref bool ___isPlayer, ref bool __state)
            {
                if (!enabled || !settings.alwaysInstantRecovery)
                    return;
                __state = ___isPlayer;
                ___isPlayer = false;
            }
            static void Postfix(bool ___isPlayer, ref bool __state)
            {
                if (!enabled || !settings.alwaysInstantRecovery)
                    return;
                ___isPlayer = __state;
            }
        }

        [HarmonyPatch(typeof(FixMachineMenuCtr), "ShowCurItem")]
        static class FixMachineMenuCtr_ShowCurItem_Patch
        {
            static void Prefix(ref bool ___isPlayer, ref bool __state)
            {
                if (!enabled || !settings.alwaysInstantRecovery)
                    return;
                __state = ___isPlayer;
                ___isPlayer = false;
            }
            static void Postfix(bool ___isPlayer, ref bool __state)
            {
                if (!enabled || !settings.alwaysInstantRecovery)
                    return;
                ___isPlayer = __state;
            }
        }

        [HarmonyPatch(typeof(FixMachineMenuCtr), "StartAutomata")]
        static class FixMachineMenuCtr_StartAutomata_Patch
        {
            static void Prefix(ref bool ___isPlayer, ref bool __state)
            {
                if (!enabled || !settings.alwaysInstantRecovery)
                    return;
                __state = ___isPlayer;
                ___isPlayer = false;
            }
            static void Postfix(bool ___isPlayer, ref bool __state)
            {
                if (!enabled || !settings.alwaysInstantRecovery)
                    return;
                ___isPlayer = __state;
            }
        }

        [HarmonyPatch(typeof(FixMachineMenuCtr), "StartAutomataResult")]
        static class FixMachineMenuCtr_StartAutomataResult_Patch
        {
            static void Prefix(ref bool ___isPlayer, ref bool __state)
            {
                if (!enabled || !settings.alwaysInstantRecovery)
                    return;
                __state = ___isPlayer;
                ___isPlayer = false;
            }
            static void Postfix(bool ___isPlayer, ref bool __state)
            {
                if (!enabled || !settings.alwaysInstantRecovery)
                    return;
                ___isPlayer = __state;
            }
        }

        [HarmonyPatch(typeof(FixMachineMenuCtr), "FreshMachineWorkInfo")]
        static class FixMachineMenuCtr_FreshMachineWorkInfo_Patch
        {
            static bool Prefix()
            {
                return (!enabled || !settings.alwaysInstantRecovery);
                    
            }
        }

        [HarmonyPatch(typeof(FixMachine), "GetItemCount")]
        static class FixMachine_GetItemCount_Patch
        {
            static bool Prefix(int itemId, ref int __result)
            {
                if (!enabled || !settings.alwaysTakeFromContainers)
                    return true;
                __result = ItemPackage.GetItemCount(itemId, true);
                return false;
            }
        }


        [HarmonyPatch(typeof(FixMachine), nameof(FixMachine.CheckMatEnough))]
        static class FixMachine_CheckMatEnough_Patch
        {
            static void Prefix(ref bool isPlayer)
            {
                if (!enabled || !settings.alwaysTakeFromContainers)
                    return;
                isPlayer = true;
            }
        }

        [HarmonyPatch(typeof(FixMachine), nameof(FixMachine.FixItemRemoveMat))]
        static class FixMachine_FixItemRemoveMat_Patch
        {
            static void Prefix(ref bool isPlayer)
            {
                if (!enabled || !settings.alwaysInstantRecovery)
                    return;
                isPlayer = false;
            }
        }

        [HarmonyPatch(typeof(FixMachine), nameof(FixMachine.GetMaxFixNum))]
        static class FixMachine_GetMaxFixNum_Patch
        {
            static void Prefix(ref bool isPlayer)
            {
                if (!enabled || !settings.alwaysTakeFromContainers)
                    return;
                isPlayer = true;
            }
        }

    }
}