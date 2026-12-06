using Harmony12;
using Pathea;
using Pathea.ActorNs;
using Pathea.AppearNs;
using Pathea.DistributeChannelNs;
using Pathea.DlcNs;
using Pathea.ItemSystem;
using Pathea.MessageSystem;
using Pathea.ModuleNs;
using Pathea.NpcAppearNs;
using PatheaScriptExt;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEngine;
using UnityModManagerNet;
using static Harmony12.AccessTools;
using static UnityModManagerNet.UnityModManager;

namespace ChangeClothes
{
    public static partial class Main
    {
        private static bool isDebug = false;

        public static void Dbgl(string str = "", bool pref = true)
        {
            if (isDebug)
            {
                Debug.Log((pref ? "ClothesChanger " : "") + str);
                return;
                using (StreamWriter w = File.AppendText(@"G:\ga\MTAP\log.txt")) 
                { 
                    w.WriteLine(str);
                }

                //File.AppendAllText(@"g:\ga\MTAP\mm\log.txt", str + Environment.NewLine);
            }
        }

        public static bool enabled;
        private static Dictionary<int, string> playerHair = new Dictionary<int, string>();
        private static Dictionary<int, string> playerHead = new Dictionary<int, string>();
        private static Dictionary<int, string> playerClothes = new Dictionary<int, string>();
        private static Dictionary<int, string> playerHat = new Dictionary<int, string>();
        private static Dictionary<string, AppearUnit> playerAppearUnits = new Dictionary<string, AppearUnit>();

        private static Dictionary<int, string> appearNames = new Dictionary<int, string>()
        {
            {10,"Arlo_Hair_001"},
            {11,"Arlo_Clothes_001"},
            {13,"Arlo_DLCHair_001"},
            {14,"Arlo_DLCHead_001"},
            {15,"Arlo_DLCClothes_001"},
            {20,"Drxu_Hair_001"},
            {21,"Drxu_Clothes_001"},
            {23,"Drxu_DLCHair_001"},
            {24,"Drxu_DLCHead_001"},
            {25,"Drxu_DLCClothes_001"},
            {26,"Drxu_Head_001"},
            {30,"Emily_Hair_001"},
            {31,"Emily_Clothes_001"},
            {32,"Emily_DLCHair_001"},
            {33,"Emily_DLCHead_001"},
            {34,"Emily_DLCClothes_001"},
            {40,"Sam_Hair_001"},
            {41,"Sam_Clothes_001"},
            {42,"Sam_DLCHair_001"},
            {43,"Sam_DLCHead_001"},
            {44,"Sam_DLCClothes_001"},
            {50,"Phyllis_Hair_001"},
            {51,"Phyllis_Clothes_001"},
            {52,"Phyllis_DLCHair_001"},
            {53,"Phyllis_DLCHead_001"},
            {54,"Phyllis_DLCClothes_001"},
            {60,"Mint_Hair_001"},
            {61,"Mint_Clothes_001"},
            {62,"Mint_DLCHair_001"},
            {63,"Mint_DLCHead_001"},
            {64,"Mint_DLCClothes_001"},
            {70,"Gust_Hair_001"},
            {71,"Gust_Clothes_001"},
            {72,"Gust_DLCHair_001"},
            {73,"Gust_DLCHead_001"},
            {74,"Gust_DLCClothes_001"},
            {80,"Ginger_Hair_001"},
            {81,"Ginger_Clothes_001"},
            {82,"Ginger_DLCHair_001"},
            {83,"Ginger_DLCHead_001"},
            {84,"Ginger_DLCClothes_001"},
            {16,"Arlo_DLCHair_002"},
            {17,"Arlo_DLCClothes_002"},
            {27,"Drxu_DLCClothes_002"},
            {35,"Emily_DLCHair_002"},
            {36,"Emily_DLCClothes_002"},
            {45,"Sam_DLCHair_002"},
            {46,"Sam_DLCClothes_002"},
            {55,"Phyllis_DLCHair_002"},
            {56,"Phyllis_DLCClothes_002"},
            {65,"Mint_DLCHair_002"},
            {66,"Mint_DLCClothes_002"},
            {75,"Gust_DLCHair_002"},
            {76,"Gust_DLCClothes_002"},
            {85,"Ginger_DLCHair_002"},
            {86,"Ginger_DLCClothes_002"}
        };
        private static List<int> clothesChangerIndexes = new List<int>()
        {
            4000063,
            4000092,
            4000003,
            4000093,
            4000091,
            4000111,
            4000035,
            4000067

        };
        private static Dictionary<int, ClothesChanger> clothesChangers = new Dictionary<int, ClothesChanger>()
        {
            { 4000063, new ClothesChanger("Arlo","Arlo",4000063, new List<int> { 10,14,11 }, new List<int> { 13,14,15 }, new List<int> { 16,14,17 }) },
            { 4000092, new ClothesChanger("Dr. Xu","Drxu",4000092, new List<int> { 20,26,21 }, new List<int> { 23,24,25 }, new List<int> { 20,26,27 }) },
            { 4000003, new ClothesChanger("Emily","Emily",4000003, new List<int> { 30,33,31 }, new List<int> { 32,33,34 }, new List<int> { 35,33,36 }) },
            { 4000093, new ClothesChanger("Ginger","Ginger",4000093, new List<int> { 80,83,81 }, new List<int> { 82,83,84 }, new List<int> { 85,83,86 }) },
            { 4000091, new ClothesChanger("Gust","Gust",4000091, new List<int> { 70,73,71 }, new List<int> { 72,73,74 }, new List<int> { 75,73,76 }) },
            { 4000111, new ClothesChanger("Mint","Mint",4000111, new List<int> { 60,63,61 }, new List<int> { 62,63,64 }, new List<int> { 65,63,66 }) },
            { 4000035, new ClothesChanger("Phyllis","Phyllis",4000035, new List<int> { 50,53,51 }, new List<int> { 52,53,54 }, new List<int> { 55,53,56 }) },
            { 4000067, new ClothesChanger("Sam","Sam",4000067, new List<int> { 40,43,41 }, new List<int> { 42,43,44 }, new List<int> { 45,43,46 }) }            
        };

        private static List<ClothesChanger> noClothes = new List<ClothesChanger>()
        {
        };
        private static UnityModManager.ModEntry context;

        public static Settings settings { get; private set; }

        private static void Load(UnityModManager.ModEntry modEntry)
        {
            context = modEntry;
            settings = Settings.Load<Settings>(modEntry);

            modEntry.OnToggle = OnToggle;
            modEntry.OnGUI = OnGUI;
            modEntry.OnSaveGUI = OnSaveGUI;
            modEntry.OnHideGUI = OnCloseGUI;
            playerClothes = new Dictionary<int, string>() { {0, "default"} };
            playerHair = new Dictionary<int, string>() { {0, "default"} };
            playerHead = new Dictionary<int, string>() { {0, "default"} };
            var cm = Singleton<ChannelMgr>.Self;
            foreach (var changer in clothesChangers.Values)
            {
                playerClothes[changer.ordinary[2]] = appearNames[changer.ordinary[2]];
                playerHead[changer.ordinary[1]] = appearNames[changer.ordinary[1]];
                playerHair[changer.ordinary[0]] = appearNames[changer.ordinary[0]];
                if (cm.IsDlcInstalled(Dlc.NpcCloth))
                {
                    playerClothes[changer.dlc1[2]] = appearNames[changer.dlc1[2]];
                    playerHead[changer.dlc1[1]] = appearNames[changer.dlc1[1]];
                    playerHair[changer.dlc1[0]] = appearNames[changer.dlc1[0]];
                }
                if (cm.IsDlcInstalled(Dlc.NpcCloth2))
                {
                    playerClothes[changer.dlc2[2]] = appearNames[changer.dlc2[2]];
                    playerHead[changer.dlc2[1]] = appearNames[changer.dlc2[1]];
                    playerHair[changer.dlc2[0]] = appearNames[changer.dlc2[0]];
                }
            }
            Dbgl("loaded arrays");

            //MessageManager.Instance.Subscribe("WakeUpScreen", new Action<object[]>(ChangeAllClothes));
            MessageManager.Instance.Subscribe("WakeUpScreenEnd", new Action<object[]>(ChangeAllClothes));

            var harmony = HarmonyInstance.Create(modEntry.Info.Id);
            harmony.PatchAll(Assembly.GetExecutingAssembly());
            wasPlayerEnabled = settings.EnablePlayerModelling;

        }

        static bool OnToggle(UnityModManager.ModEntry modEntry, bool value /* active or inactive */)
        {
            enabled = value;
            return true; // Permit or not.
        }
        private static void OnSaveGUI(UnityModManager.ModEntry modEntry)
        {
            ChangeAllClothes();
            settings.Save(modEntry);
        }
        private static void OnCloseGUI(UnityModManager.ModEntry modEntry)
        {
            settings.Save(modEntry);
            ChangeAllClothes();

        }

        private static bool wasPlayerEnabled = false;
        private static void OnGUI(UnityModManager.ModEntry modEntry)
        {
            if (settings.EnablePlayerModelling != wasPlayerEnabled && Module<Player>.Self.actor != null)
            {
                Dbgl("loading cloth");
                Module<Player>.Self.actor.ApplyCloth(false);
                wasPlayerEnabled = settings.EnablePlayerModelling;
            }
            settings.EnablePlayerModelling = GUILayout.Toggle(settings.EnablePlayerModelling, " Enable custom clothes for player", new GUILayoutOption[0]);
            bool changed = false;
            if (settings.EnablePlayerModelling)
            {
                if (!playerClothes.ContainsKey(settings.playerClothes))
                {
                    changed = true;
                    settings.playerClothes = 0;
                }
                if (!playerHead.ContainsKey(settings.playerHead))
                {
                    changed = true;
                    settings.playerHead = 0;
                }
                if (!playerHair.ContainsKey(settings.playerHair))
                {
                    changed = true;
                    settings.playerHair = 0;
                }
                GUILayout.Label(string.Format("Player clothes: <b>{0}</b>", playerClothes[settings.playerClothes]), new GUILayoutOption[0]);
                settings.playerClothes = playerClothes.Keys.ToArray()[(int)GUILayout.HorizontalSlider(settings.playerClothes, 0f, playerClothes.Count - 1, new GUILayoutOption[0])];
                GUILayout.Space(10f);
                GUILayout.Label(string.Format("Player hair: <b>{0}</b>", playerHair[settings.playerHair]), new GUILayoutOption[0]);
                settings.playerHair = playerHair.Keys.ToArray()[(int)GUILayout.HorizontalSlider(settings.playerHair, 0f, playerHair.Count - 1, new GUILayoutOption[0])];
                GUILayout.Space(10f);
                GUILayout.Label(string.Format("Player head: <b>{0}</b>", playerHead[settings.playerHead]), new GUILayoutOption[0]);
                settings.playerHead = playerHead.Keys.ToArray()[(int)GUILayout.HorizontalSlider(settings.playerHead, 0f, playerHead.Count - 1, new GUILayoutOption[0])];
                GUILayout.Space(10f);
                GUILayout.Label(string.Format("Player head offset: <b>{0:F2}</b>", settings.playerHeadOffset), new GUILayoutOption[0]);
                settings.playerHeadOffset = GUILayout.HorizontalSlider((settings.playerHeadOffset+0.25f)*100, 0f, 50, new GUILayoutOption[0])/100f - 0.25f;
                GUILayout.Space(10f);
                GUILayout.Label(string.Format("Player hair offset: <b>{0:F2}</b>", settings.playerHairOffset), new GUILayoutOption[0]);
                settings.playerHairOffset = GUILayout.HorizontalSlider((settings.playerHairOffset + 0.25f)*100, 0f, 50, new GUILayoutOption[0])/100f - 0.25f;
            }
            //GUILayout.Label(string.Format("Hair: <b>{0}</b>", hairNames[settings.PlayerHair]), new GUILayoutOption[0]);
            //settings.PlayerHair = (int)GUILayout.HorizontalSlider(settings.PlayerHair, 0f, hairs.Count - 1, new GUILayoutOption[0]);
            GUILayout.Space(20f);
            var hairList = playerHair.Keys.ToList();
            var headList = playerHead.Keys.ToList();
            var clothesList = playerClothes.Keys.ToList();
            foreach (var cc in clothesChangers.Values)
            {
                var i = clothesChangerIndexes.IndexOf(cc.id);
                if (!playerClothes.TryGetValue(settings.npcClothes[i], out var clothes))
                {
                    changed = true;
                    settings.npcClothes[i] = cc.ordinary[2];
                    clothes = playerClothes[cc.ordinary[2]];
                }
                if (!playerHair.TryGetValue(settings.npcHair[i], out var hair))
                {
                    changed = true;
                    settings.npcHair[i] = cc.ordinary[1];
                    hair = playerHair[cc.ordinary[1]];
                }
                if (!playerHead.TryGetValue(settings.npcHeads[i], out var head))
                {
                    changed = true;
                    settings.npcHeads[i] = cc.ordinary[0];
                    head = playerHead[cc.ordinary[0]];
                }
                GUILayout.Label($"<b>{cc.name}</b>", new GUILayoutOption[0]);
                GUILayout.Label(string.Format("Hair: <b>{0}</b>", hair), new GUILayoutOption[0]);
                settings.npcHair[i] = hairList[(int)GUILayout.HorizontalSlider(hairList.IndexOf(settings.npcHair[i]), 1f, hairList.Count - 1, new GUILayoutOption[0])];
                GUILayout.Space(10f);
                GUILayout.Label(string.Format("Clothes: <b>{0}</b>", clothes), new GUILayoutOption[0]);
                settings.npcClothes[i] = clothesList[(int)GUILayout.HorizontalSlider(clothesList.IndexOf(settings.npcClothes[i]), 1f, clothesList.Count - 1, new GUILayoutOption[0])];
                GUILayout.Label(string.Format("Head: <b>{0}</b>", head), new GUILayoutOption[0]);
                settings.npcHeads[i] = headList[(int)GUILayout.HorizontalSlider(headList.IndexOf(settings.npcHeads[i]), 1f, headList.Count - 1, new GUILayoutOption[0])];
                GUILayout.Space(20f);
            }
            if (changed) 
            {
                settings.Save(modEntry);
            }
        }

        private static void ChangeAllClothes(object[] obj = null)
        {
            if (!enabled)
                return;

            if(Module<Player>.Self?.actor != null)
            {
                Module<Player>.Self.actor.ApplyCloth(false);
            }


            foreach (var cc in clothesChangers.Values)
            {
                var i = clothesChangerIndexes.IndexOf(cc.id);
                Actor actor = Module<ActorMgr>.Self?.Get(cc.id);
                if (actor == null)
                {
                    continue;
                }
                ChangeClothes(actor, settings.npcHair[i], settings.npcClothes[i], settings.npcHeads[i]);
            }
        }


        private static void ChangeClothes(Actor actor, int hairId, int clothesId, int headId)
        {
            if (!enabled)
                return;

            Dictionary<int, AppearDBData> appearDbDatas = AccessTools.FieldRefAccess<NpcAppearModule, Dictionary<int, AppearDBData>>(NpcAppearModule.Self,"m_AppearDBDataDic");
            
            Dbgl($"changing clothes for {actor.ActorName}");


            NpcAppear component = actor.GetComponent<NpcAppear>();
            if (component == null || !appearDbDatas.ContainsKey(hairId) || !appearDbDatas.ContainsKey(clothesId))
            {
                Dbgl($"no npcappear for {actor.ActorName}");
                return;
            }
            if (hairId > -1)
                component.SetPart(appearDbDatas[hairId]);
            if(clothesId > -1)
                component.SetPart(appearDbDatas[clothesId]);
            if(headId > -1)
                component.SetPart(appearDbDatas[headId]);

        }


        [HarmonyPatch(typeof(AppearTarget), "BuildMesh", new Type[] { typeof(List<AppearUnit>), typeof(AppearData), typeof(AppearUnit), typeof(string) })]
        static class BuildMesh1_Patch
        {
            static void Prefix(AppearTarget __instance, AppearData appearData, ref List<AppearUnit> units)
            {
                Dbgl($"Building player mesh");

                if (!enabled || !settings.EnablePlayerModelling)
                    return;

                for (int i = 0; i < units.Count; i++)
                {
                    //Dbgl(units[i].name + " " + units[i].Part + " "+ (units[i].Smr != null && units[i].Smr.rootBone != null? units[i].Smr.rootBone.position+"" : ""));
                    bool isFemale = units[i].name.StartsWith("AppearUnit_Linda");

                    if (units[i].Part == AppearPartEnum.Body && settings.playerClothes > 0)
                    {
                        if (!playerAppearUnits.ContainsKey(units[i].name))
                        { 
                            playerAppearUnits.Add(units[i].name, GameObject.Instantiate<AppearUnit>(units[i]));
                        }
                        units[i] = playerAppearUnits[units[i].name];
                        units[i].Smr = Singleton<ResMgr>.Instance.LoadSyncByType<NpcAppearUnit>(AssetType.NpcAppear, playerClothes[settings.playerClothes]).smrs[0];
                        for (int j = 0; j < units[i].Smr.bones.Length; j++)
                        {
                            
                            if (units[i].Smr.bones[j].name == "Bip001 Spine1")
                            {
                                if (isFemale)
                                {
                                    Transform bone = Transform.Instantiate(units[i].Smr.bones[j], units[i].Smr.bones[j].parent, false);
                                    units[i].Smr.bones[j] = bone;
                                    units[i].Smr.bones[j].name = "Bip001 Spine2";
                                }
                            }
                        }

                    }
                    if (units[i].Part == AppearPartEnum.Foot && settings.playerClothes > 0)
                    {
                        if (settings.playerHair > 0)
                        {
                            //units[i] = GameObject.Instantiate<AppearUnit>(units[i], units[i].);
                            units[i].Smr = null;
                        }
                    }
                    else if (units[i].Part == AppearPartEnum.Head && units[i].Smr != null && units[i].Smr.bones != null)
                    {
                        if (isFemale)
                        {
                            units[i].Smr.rootBone.position = new Vector3(0, 1.13f+settings.playerHeadOffset, 0);
                        }
                        else
                        {
                            units[i].Smr.rootBone.position = new Vector3(0, 1f + settings.playerHeadOffset, 0);
                        }

                    }
                    else if (units[i].Part == AppearPartEnum.Hair && units[i].Smr != null && units[i].Smr.bones != null)
                    {
                        if(settings.playerHair > 0) 
                        {
                            if (!playerAppearUnits.ContainsKey(units[i].name))
                            { 
                                playerAppearUnits.Add(units[i].name, GameObject.Instantiate<AppearUnit>(units[i]));
                            }
                            units[i] = playerAppearUnits[units[i].name];
                            units[i].Smr = Singleton<ResMgr>.Instance.LoadSyncByType<NpcAppearUnit>(AssetType.NpcAppear, playerHair[settings.playerHair]).smrs[0];
                        }
                        if (isFemale)
                        {
                            units[i].Smr.rootBone.position = new Vector3(0, 1.35f + settings.playerHeadOffset + settings.playerHairOffset, 0);
                        }
                        else
                        {
                            units[i].Smr.rootBone.position = new Vector3(0, 1.40f + settings.playerHeadOffset + settings.playerHairOffset, 0);
                        }
                    }
                }

            }
            static void Postfix(AppearTarget __instance, ref SkinnedMeshRenderer __result)
            {
                if (!enabled || !settings.EnablePlayerModelling)
                    return;

                List<string> bones = new List<string>();
                for (int j = 0; j < __result.bones.Length; j++)
                {
                    if (__result.bones[j].name == "Bip001 Spine2")
                    {
                        //Dbgl(__result.bones[j].name + " " + __result.bones[j].position);
                    }
                }
                //Dbgl(string.Join("\r\n", bones.ToArray()));
            }
        }
        //[HarmonyPatch(typeof(ActorEquip), "ApplyCloth")]
        static class ApplyCloth_Patch
        {
            static void Postfix(GameObject ___clothRoot)
            {
                if (!enabled || !settings.EnablePlayerModelling)
                    return;

                Transform[] boneA = ___clothRoot.GetComponentsInChildren<Transform>();

                List<string> bones = new List<string>();
                for (int j = 0; j < boneA.Length; j++)
                {
                    bones.Add(boneA[j].name + " " + boneA[j].position + " " + boneA[j].localPosition);
                    if (boneA[j].name.Contains("Spine"))
                    {
                        //boneA[j].position += new Vector3(0, 0, j / 2f);
                        //boneA[j].position += new Vector3(2f,0,0);
                        //boneA[j].localPosition += new Vector3(0,2f,0);

                    }
                }
                Dbgl(string.Join("\r\n", bones.ToArray()));
            }
        }


        [HarmonyPatch(typeof(NpcAppear), "InitAppear")]
        static class InitAppear_Patch
        {
            static void Postfix(NpcAppearDBData npcAppearDBData, NpcAppearData appearData, Actor actor)
            {
                if (!enabled)
                    return;
                var id = actor.InstanceId;
                var i = clothesChangerIndexes.IndexOf(id);
                if(i < 0)
                {
                    return;
                }
                Dbgl($"setting appear for actor {actor.ActorName}, index {i}, id {id}");

                bool changed = false;
                if (!playerClothes.ContainsKey(settings.npcClothes[i]))
                {
                    Dbgl($"actor {actor.ActorName} has invalid clothes {settings.npcClothes[i]}, changing to default");
                    changed = true;
                    settings.npcClothes[i] = clothesChangers[id].ordinary[2];
                }
                if (!playerHair.ContainsKey(settings.npcHair[i]))
                {
                    Dbgl($"actor {actor.ActorName} has invalid hair {settings.npcHair[i]}, changing to default");
                    changed = true;
                    settings.npcHair[i] = clothesChangers[id].ordinary[1];
                }
                if (!playerHead.ContainsKey(settings.npcHeads[i]))
                {
                    Dbgl($"actor {actor.ActorName} has invalid head {settings.npcHeads[i]}, changing to default");
                    changed = true;
                    settings.npcHeads[i] = clothesChangers[id].ordinary[0];
                }
                if (changed)
                {
                    settings.Save(context);
                }
                Dictionary<int, AppearDBData> appearDbDatas = AccessTools.FieldRefAccess<NpcAppearModule, Dictionary<int, AppearDBData>>(Module<NpcAppearModule>.Self, "m_AppearDBDataDic");
                NpcAppear component = actor.GetComponent<NpcAppear>();
                if (component == null)
                {
                    Dbgl("actor does not have npcappear");
                    return;
                }
                Dbgl($"i {i} hair setting {settings.npcHair[i]} actor hair: {playerHair[settings.npcHair[i]]}");
                //if(settings.hairs[i] != 0)
                component.SetPart(appearDbDatas[settings.npcHair[i]]);
                Dbgl($"actor clothes: {playerClothes[settings.npcClothes[i]]}");
                //if (settings.clothes[i] != 0)
                component.SetPart(appearDbDatas[settings.npcClothes[i]]);
                Dbgl($"actor head: {playerHead[settings.npcHeads[i]]}");
                //if (settings.clothes[i] != 0)
                component.SetPart(appearDbDatas[settings.npcHeads[i]]);

            }
        }

        //[HarmonyPatch(typeof(Actor), "RefreshMeshReference")]
        static class RefreshMeshReference_Patch
        {
            static void Prefix(Actor __instance, SkinnedMeshRenderer meshRenderer)
            {
                if (!enabled)
                    return;

                if (__instance.ActorName != "Phyllis")
                    return;

                List<string> bones = new List<string>();
                for (int j = 0; j < meshRenderer.bones.Length; j++)
                {
                    bones.Add(meshRenderer.bones[j].name + " " + meshRenderer.bones[j].position);
                }
                //Dbgl("\r\nPhyllis bones: \r\n"+string.Join("\r\n", bones.ToArray()));

            }
        }
        //[HarmonyPatch(typeof(NpcAppear), "RebuildMesh", new Type[] { typeof(List<NpcAppearUnit>), typeof(Transform), typeof(SkinnedMeshRenderer[]) })]
        static class RebuildMesh2_Patch
        {
            static void Prefix(ref List<NpcAppearUnit> npcAppearUnits)
            {
                if (!enabled)
                    return;
            }
        }

        //[HarmonyPatch(typeof(Actor), "Start")]
        private static class Actor_Start_Patch
        {
            private static void Postfix(ref Actor __instance, ref SkinnedMeshRenderer ___skinnedMeshRenderer)
            {
                FieldRef<Actor, SkinnedMeshRenderer> rendererByRef = FieldRefAccess<Actor, SkinnedMeshRenderer>("skinnedMeshRenderer");

                if (__instance.InstanceId == 4000050)
                {
                    if (___skinnedMeshRenderer != null)
                    {
                        ___skinnedMeshRenderer.sharedMesh = rendererByRef(ActorMgr.Self.Get(4000011)).sharedMesh;
                    }
                }
            }
        }
        //[HarmonyPatch(typeof(ActorInfo), "Instantiate")]
        private static class ActorInfo_Instantiate_Patch
        {
            private static void Prefix(ref ActorInfo __instance, ref string ___model)
            {
                if(___model == "Actor/Npc_Alice")
                {
                    ___model = "Actor/Npc_Ursula";
                }
            }
        }

        //[HarmonyPatch(typeof(NpcAppearModule), "AfterPlayerAwake")]
        static class NpcAppearModule_AfterPlayerAwake_Patch
        {
            static void Prefix(NpcAppearModule __instance, ref Dictionary<int, NpcAppearDBData> ___m_NpcAppearDBDataDir)
            {
                return;
                if (!enabled)
                    return;

                NpcAppearDBData phyllisData = ___m_NpcAppearDBDataDir[4000035];
                NpcAppear phyllisAppear = ActorMgr.Self.Get(4000035).GetComponent<NpcAppear>();

                foreach (ClothesChanger cc in noClothes)
                {
                    continue;
                    ___m_NpcAppearDBDataDir.Add(cc.id, phyllisData);
                    Actor actor = ActorMgr.Self.Get(cc.id);
                    actor.gameObject.AddComponent<NpcAppear>();
                    NpcAppear component = actor.GetComponent<NpcAppear>();
                    AccessTools.FieldRefAccess<NpcAppear, Dictionary<int, AppearDBData>>(component, "m_DefaultAppearDBDatas") = AccessTools.FieldRefAccess<NpcAppear, Dictionary<int, AppearDBData>>(phyllisAppear, "m_DefaultAppearDBDatas");
                    AccessTools.FieldRefAccess<NpcAppear, int[]>(component, "defaultAppearIDs") = AccessTools.FieldRefAccess<NpcAppear, int[]>(phyllisAppear, "defaultAppearIDs");
                    AccessTools.FieldRefAccess<NpcAppear, Transform>(component, "m_BoneRoot") = AccessTools.FieldRefAccess<NpcAppear, Transform>(phyllisAppear, "m_BoneRoot");
                    AccessTools.FieldRefAccess<NpcAppear, SkinnedMeshRenderer[]>(component, "m_Smrs") = AccessTools.FieldRefAccess<NpcAppear, SkinnedMeshRenderer[]>(phyllisAppear, "m_Smrs");
                    //component.InitAppear(phyllisData, phyllisAppear.appearData, actor);
                    typeof(NpcAppearModule).GetMethod("InitNPCAppear", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(__instance, new object[] { cc.id, phyllisAppear.appearData, phyllisAppear.npcAppearDBData });
                    //typeof(NpcAppear).GetProperty("appearData").SetValue(component, phyllisAppear.appearData, null);
                    //AccessTools.FieldRefAccess<NpcAppear, Dictionary<int, AppearDBData>>(component, "m_DefaultAppearDBDatas") = AccessTools.FieldRefAccess<NpcAppear, Dictionary<int, AppearDBData>>(phyllisAppear, "m_DefaultAppearDBDatas");
                    //AccessTools.FieldRefAccess<NpcAppear, Actor>(component, "m_Actor") = actor;
                }
            }
        }
        //[HarmonyPatch(typeof(NpcAppear), "SetAppearPart")]
        static class SetAppearPart_Patch
        {
            static void Prefix(object appearPart)
            {
                if (!enabled)
                    return;

                if (appearPart == null)
                {
                    Dbgl("appearPart is null");
                }
            }
        }
        //[HarmonyPatch(typeof(Player), "ApplySubModel")]
        static class Player_ApplySubModel_Patch
        {
            static void Postfix(ActorEquip.EEquipSlot slot, ItemEquipmentCmpt Equipment)
            {
                Dbgl($"applying submodel to slot {slot}");
                if (!enabled || Equipment == null)
                    return;

                string text = Equipment.SubPathWoman;
                if (text != null)
                {
                    Dbgl($"applying submodel {text}");
                    Actor emily = ActorMgr.Self.Get(4000003);
                    Actor alice = ActorMgr.Self.Get(4000050);

                    typeof(Actor).GetField("subModels",BindingFlags.NonPublic | BindingFlags.Instance).SetValue(emily, typeof(Actor).GetField("subModels", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(Module<Player>.Self.actor));
                    typeof(Actor).GetField("subModels",BindingFlags.NonPublic | BindingFlags.Instance).SetValue(alice, typeof(Actor).GetField("subModels", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(Module<Player>.Self.actor));


                    ActorMgr.Self.Get(4000035).ApplySubModel((int)slot, Equipment.SubPathWoman);
                    ActorMgr.Self.Get(4000003).ApplySubModel((int)slot, Equipment.SubPathWoman);
                    ActorMgr.Self.Get(4000050).ApplySubModel((int)slot, Equipment.SubPathWoman);
                }

            }
        }
        //[HarmonyPatch(typeof(Player), "UpdateAppear")]
        static class Player_UpdateAppear_Patch
        {
            static void Postfix(Player __instance)
            {
                if (!enabled)
                    return;

                string[] array = new string[5];
                for (int i = 0; i < array.Length; i++)
                {
                    AppearPartEnum part = (AppearPartEnum)i;
                    ActorEquip.EEquipSlot eequipSlot = ActorEquip.AppaerPartEnumToEEquipSlot(part);
                    if (eequipSlot != ActorEquip.EEquipSlot.Max)
                    {
                        array[i] = __instance.GetInfo(__instance.bag.EquipSlot.GetItemEquipmentCmpt(eequipSlot));
                    }
                }

                Dbgl($"updating appearances");

                Actor emily = ActorMgr.Self.Get(4000003);
                Actor alice = ActorMgr.Self.Get(4000050);

                emily.gameObject.AddComponent<ActorEquip>();
                alice.gameObject.AddComponent<ActorEquip>();

                ActorMgr.Self.Get(4000003).SetEquipInfo(array);
                ActorMgr.Self.Get(4000050).SetEquipInfo(array);

                AccessTools.FieldRefAccess<ActorEquip, string[]>(emily.GetComponent<ActorEquip>(), "nudeAppearUnits") = Module<Player>.Self.actor.GetComponent<ActorEquip>().GetCurrentNudeAppearsPath();
                AccessTools.FieldRefAccess<ActorEquip, string[]>(emily.GetComponent<ActorEquip>(), "equipAppearUnits") = Module<Player>.Self.actor.GetComponent<ActorEquip>().GetCurrentNudeAppearsPath();
                AccessTools.FieldRefAccess<ActorEquip, string[]>(alice.GetComponent<ActorEquip>(), "nudeAppearUnits") = Module<Player>.Self.actor.GetComponent<ActorEquip>().GetCurrentNudeAppearsPath();
                AccessTools.FieldRefAccess<ActorEquip, string[]>(alice.GetComponent<ActorEquip>(), "equipAppearUnits") = Module<Player>.Self.actor.GetComponent<ActorEquip>().GetCurrentNudeAppearsPath();

                emily.ApplyCloth(true);
                alice.ApplyCloth(true);
            }
        }

        //[HarmonyPatch(typeof(AppearData), "Default")]
        static class AppearData_Default_Patch
        {
            static void Prefix(ref AppearDataAsset asset)
            {
                if (!enabled)
                    return;

                if(asset == null)
                {
                    asset = AccessTools.FieldRefAccess<ActorEquip, AppearDataAsset>(Module<Player>.Self.actor.GetComponent<ActorEquip>(), "defaultAsset");
                }
            }
        }

    }
}
