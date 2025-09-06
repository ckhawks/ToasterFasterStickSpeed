using HarmonyLib;

namespace FasterStickSpeed;

public class StickPositionerPatch
{
    const float skaterStickSpeedLimit = 1500;
    
    [HarmonyPatch(typeof(StickPositioner), "Awake")]
    public class StickPositionerAwakePatch
    {
        [HarmonyPostfix]
        public static void Postfix(StickPositioner __instance, ref float ___outputMin, ref float ___outputMax)
        {
            ___outputMin = -skaterStickSpeedLimit;
            ___outputMax = skaterStickSpeedLimit;
        }
    }
}