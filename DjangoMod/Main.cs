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

namespace DjangoMod
{
    public static class Main
    {
        public static bool enabled;
        private static bool isDebug = true;
        private static int halfWidth = 50;
        private static string templateStr;
        private static string[] languages = new string[]
        {
            "Chinese",
            "English",
            "German",
            "French",
            "T_Chinese",
            "Italian",
            "Spanish",
            "Japanese",
            "Russian",
            "Turkish",
            "Korean",
            "Portuguese",
            "Vietnamese",
        };

        public static void Dbgl(string str = "", bool pref = true)
        {
            if (isDebug)
                Debug.Log((pref ? "DjangoMod " : "") + str);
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
            settings.infiniteRecipes = GUILayout.Toggle(settings.infiniteRecipes, "Allow infinite recipe inquiries");
            settings.onlyUnlearned = GUILayout.Toggle(settings.onlyUnlearned, "Only offer unlearned recipes");
            settings.showRecipeNames = GUILayout.Toggle(settings.showRecipeNames, "Show recipe names");

        }


        // Called when the mod is turned to on/off.
        static bool OnToggle(UnityModManager.ModEntry modEntry, bool value /* active or inactive */)
        {
            enabled = value; 
            return true; // Permit or not.
        }


        [HarmonyPatch(typeof(InquireRecipeManager), nameof(InquireRecipeManager.LearnToday))]
        [HarmonyPatch(MethodType.Getter)]
        static class InquireRecipeManager_LearnToday_Patch
        {
            static bool Prefix(ref bool __result)
            {
                if (!enabled || !settings.infiniteRecipes)
                    return true;
                return false;
            }
        }

        [HarmonyPatch(typeof(TextMgr), nameof(TextMgr.GetStr), new Type[] { typeof(int), typeof(int) })]
        static class TextMgr_GetStr_Patch
        {
            static bool Prefix(int id, ref string __result)
            {
                if (!enabled || !settings.showRecipeNames || id != 283039 || templateStr == null)
                    return true;
                Dbgl($"Replacing string with template");
                __result = templateStr;
                return false;
            }
        }

        [HarmonyPatch(typeof(InquireRecipeState), "TellThreeRecipe")]
        static class InquireRecipeState_TellThreeRecipe_Patch
        {
            static void Prefix()
            {
                var lang = languages[Singleton<OptionsMgr>.Instance.LanguageGame];
                templateStr = File.ReadAllLines(Path.Combine(context.Path, "template.txt")).FirstOrDefault(s => s.StartsWith(lang)).Substring(lang.Length + 1).Replace("\\n", "\n");
            }
            static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
            {
                Dbgl($"Transpiling InquireRecipeState_TellThreeRecipe");

                var codes = new List<CodeInstruction>(instructions);
                for (int i = 0; i < codes.Count; i++)
                {
                    if (codes[i].operand is MethodInfo mi && mi == AccessTools.Method(typeof(ItemDataMgr), nameof(ItemDataMgr.GetItemName)))
                    {
                        Dbgl($"Adding method to replace item name");

                        codes.Insert(i, new CodeInstruction(OpCodes.Call, AccessTools.Method(typeof(InquireRecipeState_TellThreeRecipe_Patch), nameof(InquireRecipeState_TellThreeRecipe_Patch.SwitchItemId))));
                        codes.Insert(i, new CodeInstruction(OpCodes.Ldloc_3));
                        break;
                    }
                }
                return codes.AsEnumerable();
            }
            private static int SwitchItemId(int ing, int food)
            {
                if (!enabled || !settings.showRecipeNames)
                    return ing;
                return food;
            }
        }


        [HarmonyPatch(typeof(InquireRecipeManager), nameof(InquireRecipeManager.GetTodayRecipe))]
        static class InquireRecipeManager_GetTodayRecipe_Patch
        {
            static void Postfix(InquireRecipeManager __instance, Dictionary<int, int> ___toldRecipes, ref List<int> __result)
            {

                if (!enabled || !settings.onlyUnlearned)
                    return;
                var recipesCanTell = __instance.GetRecipesCanTell().Where(i => !___toldRecipes.ContainsKey(i));
                List<int> result = new List<int>();
                int tries = 0;
                for(int i = 0; i < __result.Count && i < recipesCanTell.Count(); i++)
                {
                    int which = recipesCanTell.ElementAt(UnityEngine.Random.Range(0, recipesCanTell.Count() - 1));
                    while (result.Contains(which))
                    {
                        which = recipesCanTell.ElementAt(UnityEngine.Random.Range(0, recipesCanTell.Count() - 1));
                        tries++;
                        if(tries > 100)
                        {
                            __result = result;
                            return;
                        }
                    }
                    result.Add(which);
                }
                __result = result;
            }
        }
    }
}