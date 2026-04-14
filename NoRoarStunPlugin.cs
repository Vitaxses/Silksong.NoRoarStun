using BepInEx;
using HarmonyLib;
using HutongGames.PlayMaker.Actions;

namespace NoRoarStun;

[BepInAutoPlugin(id: "io.github.vitaxses.noroarstun")]
public partial class NoRoarStunPlugin : BaseUnityPlugin
{
    private void Awake()
    {
        new Harmony(Id).PatchAll();
        Logger.LogInfo($"Plugin {Name} ({Id}) has loaded!");
    }

    
    [HarmonyPatch(nameof(StartRoarEmitter.OnEnter))]
    public static class StartRoarEmitterPatch
    {
        [HarmonyPatch(typeof(StartRoarEmitter))]
        [HarmonyPrefix]
        static void StartRoarEmitter_Prefix_OnEnter(StartRoarEmitter __instance)
        {
            __instance.stunHero.Value = false;
        }

        [HarmonyPatch(typeof(StartRoarEmitterV2))]
        [HarmonyPrefix]
        static void StartRoarEmitterV2_Prefix_OnEnter(StartRoarEmitterV2 __instance)
        {
            __instance.stunHero.Value = false;
        }
    }
}
