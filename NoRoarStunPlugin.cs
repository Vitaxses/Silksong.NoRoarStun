using BepInEx;
using BepInEx.Configuration;
using HarmonyLib;
using HutongGames.PlayMaker;
using HutongGames.PlayMaker.Actions;
using Silksong.FsmUtil;

namespace NoRoarStun;

[BepInDependency(Silksong.FsmUtil.Plugin.Id)]
[BepInAutoPlugin(id: "io.github.vitaxses.noroarstun")]
public partial class NoRoarStunPlugin : BaseUnityPlugin
{
    public enum GauntletType
    {
        NoStun,
        SkipScream
    }

    public static ConfigEntry<GauntletType> GauntletSkipType = null!;

    private void Awake()
    {
        Logger.LogInfo($"Plugin {Name} ({Id}) has loaded!");
        
        new Harmony(Id).PatchAll();

        GauntletSkipType = Config.Bind("General", "Enemy Gauntlet Mode", GauntletType.NoStun, "");
    }
    
    [HarmonyPatch(nameof(StartRoarEmitter.OnEnter))]
    public static class StartRoarEmitterPatch
    {
        [HarmonyPatch(typeof(StartRoarEmitter))]
        [HarmonyPrefix]
        static void StartRoarEmitter_Prefix_OnEnter(StartRoarEmitter __instance)
        {
            if (__instance.State.Name == "Roar" && GameManager.instance.sceneName == "Slab_10b") // First Sinner
                return;
            
            __instance.stunHero.Value = false;
        }

        [HarmonyPatch(typeof(StartRoarEmitterV2))]
        [HarmonyPrefix]
        static void StartRoarEmitterV2_Prefix_OnEnter(StartRoarEmitterV2 __instance)
        {
            __instance.stunHero.Value = false;
        }
    }
    
    [HarmonyPatch(typeof(PlayMakerFSM), nameof(PlayMakerFSM.Awake))]
    public static class FsmPatch
    {
        [HarmonyPostfix]
        static void Postfix_OnEnter(PlayMakerFSM __instance)
        {
            string sceneName = GameManager.GetBaseSceneName(__instance.gameObject.scene.name);

            if (__instance is { FsmName: "Control", name: "Start Range"} && sceneName == "Hang_04")
            {
                if (GauntletSkipType.Value == GauntletType.SkipScream)
                {
                    __instance.ChangeTransition("State", "UNWOKEN", "Woken");
                    return;
                }
                
                __instance.ChangeTransition("Pull Quake", FsmEvent.Finished.Name, "Wake");
                __instance.GetLastActionOfType<SendEventByName>("Roar Lock")?.enabled = false;
            }
            
            else 
            
            if (sceneName == "Library_02" && __instance.FsmName == "Control" && __instance.name.StartsWith("Schola"))
            {
                if (GauntletSkipType.Value == GauntletType.SkipScream)
                {
                    __instance.DisableActions("Roar", 1, 4, 5, 6, 7);
                    __instance.GetFirstActionOfType<PlayerDataBoolTest>("Wake Threads")?.isFalse = FsmEvent.GetFsmEvent("REFIGHT");
                    return;
                }
                
                __instance.GetLastActionOfType<SendEventByName>("Roar")?.enabled = false;
            } 
            
            else 
            
            if (sceneName == "Song_04" && __instance is { FsmName: "Control", name: "Wake Scene" })
            {
                if (GauntletSkipType.Value == GauntletType.SkipScream)
                {
                    __instance.ChangeTransition("State", "UNWOKEN", "Woken");
                    return;
                }
                
                __instance.GetLastActionOfType<SendEventByName>("Roar Lock")?.enabled = false;
            }
        }
    }
}
