using Ccc;
using Harmony12;
using InquireRecipeNs;
using Pathea;
using Pathea.AudioNs;
using Pathea.CameraSystemNs;
using Pathea.Conversations;
using Pathea.FavorSystemNs;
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

namespace GiftLimits
{
    public static class Main
    {
        public static bool enabled;
        private static bool isDebug = true;
        public static void Dbgl(string str = "", bool pref = true)
        {
            if (isDebug)
                Debug.Log((pref ? "GiftLimits " : "") + str);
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
            settings.InfinteGifts = GUILayout.Toggle(settings.InfinteGifts, "Allow infinite gifts");
            GUILayout.BeginHorizontal();
            GUILayout.Label("Daily Gift Limit", new GUILayoutOption[] { GUILayout.Width(100) });
            if(int.TryParse(GUILayout.TextField(settings.DailyGifts.ToString(), new GUILayoutOption[] { GUILayout.Width(50) }), out var i))
            {
                settings.DailyGifts = i;
            }
            GUILayout.EndHorizontal();
        }


        // Called when the mod is turned to on/off.
        static bool OnToggle(UnityModManager.ModEntry modEntry, bool value /* active or inactive */)
        {
            enabled = value; 
            return true; // Permit or not.
        }


        [HarmonyPatch(typeof(Player), nameof(Player.TodayCanGiveGift))]
        static class Player_TodayCanGiveGift_Patch
        {
            static bool Prefix(ref bool __result)
            {
                if (!enabled || !settings.InfinteGifts)
                    return true;
                __result = true;
                return false;
            }
        }

        [HarmonyPatch(typeof(FavorBehavior_GiveGift), "Pathea.FavorSystemNs.IFavorBehavior.Init")]
        static class FavorBehavior_GiveGift_Init_Patch
        {
            static void Prefix(object[] args)
            {
                if (!enabled)
                    return;
                foreach(var arg in args)
                {
                    if (arg is GiveGiftInitArg g)
                    {
                        g.MaxGiveNormalGiftCount = settings.DailyGifts;
                    }
                }
            }
        }
    }
}