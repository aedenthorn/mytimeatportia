using Harmony12;
using Hont.ExMethod.Collection;
using NovaEnv;
using Pathea;
using Pathea.ACT;
using Pathea.ActorNs;
using Pathea.ItemSystem;
using Pathea.Missions;
using Pathea.ModuleNs;
using Pathea.NotebookSystem;
using PatheaScriptExt;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;
using UnityModManagerNet;
using static Pathea.ActorMotor;
using static Pathea.ScreenMaskNs.LoadingMask;
using Random = UnityEngine.Random;

namespace ResearchManager
{
    public class Main
    {
        public static Settings settings { get; private set; }
        public static bool enabled;
        private static float standardWidth = 200f;
        private static float halfWidth = 100f;
        private static float shortWidth = 50f;
        private static string message = "";
        private static string numTemp = null;
        private static readonly bool isDebug = true;
        private static Dictionary<int, string> intToString = new Dictionary<int, string>();

        public static void Dbgl(string str = "", bool pref = true)
        {
            if (isDebug)
                Debug.Log((pref ? "ResearchManager " : "") + str);
        }

        public static void Load(UnityModManager.ModEntry modEntry)
        {
            settings = Settings.Load<Settings>(modEntry);

            modEntry.OnGUI = OnGUI;
            modEntry.OnSaveGUI = OnSaveGUI;
            modEntry.OnToggle = OnToggle;
            modEntry.OnShowGUI = OnShowGUI;

            var harmony = HarmonyInstance.Create(modEntry.Info.Id);
            harmony.PatchAll(Assembly.GetExecutingAssembly());
        }

        private static void OnShowGUI(UnityModManager.ModEntry entry)
        {
            Dbgl("Showing GUI");
            var mgr = Module<BlueprintResearchManager>.Self;
            if (mgr.curCreationId == -1)
                return;
            numTemp = mgr.EstimatedTime.ToString();
            Dbgl($"Creating {intToString[mgr.curCreationId]}; Speed {mgr.CurSpeed}, complete {mgr.curProgress}, time {numTemp}");
            message = null;
        }

        // Called when the mod is turned to on/off.
        static bool OnToggle(UnityModManager.ModEntry modEntry, bool value /* active or inactive */)
        {
            enabled = value;
            return true; // Permit or not.
        }
        private static void OnSaveGUI(UnityModManager.ModEntry modEntry)
        {
            settings.Save(modEntry);
        }

        private static void OnGUI(UnityModManager.ModEntry modEntry)
        {
            if (!string.IsNullOrEmpty(message))
            {
                GUILayout.Label(message);
                GUILayout.Space(20);
            }
            var curResearch = Module<BlueprintResearchManager>.Self.curCreationId;
            var research = curResearch == -1 ? "None" : intToString[curResearch];
            GUILayout.Label($"Current Research: {research}");
            if (curResearch != -1)
            {
                if(GUILayout.Button("Random", new GUILayoutOption[] { GUILayout.Width(halfWidth) }))
                {

                    message = RandomResearch();
                }
                foreach (var i in intToString)
                {
                    if (i.Key != curResearch && GUILayout.Button($"{i.Value}", new GUILayoutOption[] { GUILayout.Width(standardWidth) }))
                    {
                        SetResearch(i.Key);
                        break;
                    }
                }
                var mgr = Module<BlueprintResearchManager>.Self;
                GUILayout.Space(20);
                GUILayout.BeginHorizontal();
                GUILayout.Label("Days Left:", new GUILayoutOption[] { GUILayout.Width(halfWidth) });

                numTemp = GUILayout.TextField(numTemp, new GUILayoutOption[] { GUILayout.Width(shortWidth) });
                if(GUILayout.Button("Set", new GUILayoutOption[] { GUILayout.Width(halfWidth) }) && int.TryParse(numTemp, out var d) && d >= 0)
                {
                    mgr.curProgress = 1 - (mgr.CurSpeed * d);
                    if (mgr.curProgress >= 1f)
                    {
                        mgr.curState = BlueprintResearchManager.ResearchState.Finish;
                        AccessTools.Method(typeof(BlueprintResearchManager), "WakeUpRefresh").Invoke(mgr, new object[0]);
                        message = $"Research Finished!";
                    }
                    else
                    {

                        message = $"Set days to {numTemp}";
                    }
                }
                GUILayout.EndHorizontal();
            }
        }

        private static string RandomResearch()
        {
            if(!intToString.Any())
                return "No items in research list.";
            var id = intToString.Keys.ElementAt(UnityEngine.Random.Range(0, intToString.Keys.Count - 1));
            SetResearch(id);
            return $"Set research to {intToString[id]}.";
        }

        private static void SetResearch(int id)
        {
            var mgr = Module<BlueprintResearchManager>.Self;
            mgr.curCreationId = id;
            AccessTools.Method(typeof(BlueprintResearchManager), "CreatePreviewModel").Invoke(mgr, new object[] { });
            AccessTools.Method(typeof(BlueprintResearchManager), "RandomImproveItem").Invoke(mgr, new object[] { });
        }

        [HarmonyPatch(typeof(ResearchChoice), "LoadDataBase")]
        public static class ResearchChoice_LoadDataBase_Patch
        {
            public static void Postfix()
            {
                intToString.Clear();
                var itemMgr = Module<ItemDataMgr>.Self;
                using (List<ResearchChoice>.Enumerator enumerator = ResearchChoice.GetSortedAllRefData().GetEnumerator())
                {
                    while (enumerator.MoveNext())
                    {
                        ResearchChoice rc = enumerator.Current;
                        foreach(var c in rc.creationList)
                        {
                            var data = CreationRefData.GetRefData(c.id);
                            if(data != null)
                            {
                                var name = TextMgr.GetStr(itemMgr.GetItemName(data.itemId));
                                intToString[c.id] = name;
                                Dbgl($"{c.id} {name}");
                            }
                        }

                    }
                }
                Dbgl($"Loaded {intToString.Count} items");
            }
        }

    }
}
