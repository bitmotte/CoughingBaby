using HarmonyLib;

namespace CoughingBaby;

[HarmonyPatch(typeof(HellMap), "Start")]
class SpecificPatch
{
    static void Postfix()
    {
        //Plugin.Logger.LogInfo(Plugin.sceneName);
        if(Plugin.sceneName == "ab5460c767500b748a7f5497682ffc63") {
            Replace.HurtbreakWonderland();
        }
        if(Plugin.sceneName == "45addc6c3730dae418321e00af1116c5") {
            Replace.ThroughTheMirror();
        }
        if(Plugin.sceneName == "4d0787cb97dbde141b6957720788c4dd") {
            Replace.DisintegrationLoop();
        }
    }
}