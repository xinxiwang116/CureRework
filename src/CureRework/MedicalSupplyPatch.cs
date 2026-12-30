using System;
using HarmonyLib;

namespace CureRework
{
    /// <summary>
    /// 中国医疗物资事件：在 10 天窗口内把指定国家的 localLethality 读取值 ×0.80（当地病死率 −20%）。
    /// 原版 cure 的 localLethality 由 native 每回合写入 mData，只有在 getter 上乘系数才不会下一回合被覆盖。
    /// </summary>
    [HarmonyPatch(typeof(SPLocalDisease), "get_localLethality")]
    public static class MedicalSupplyLethalityPatch
    {
        [HarmonyPostfix]
        private static void Postfix(SPLocalDisease __instance, ref float __result)
        {
            try
            {
                if (__instance == null || __result <= 0f) return;
                Disease d = __instance.disease;
                if (d == null) return;
                CureState st = CureStates.TryGet(d);
                if (st == null || st.MedicalSupplyUntil.Count == 0) return;
                Country c = __instance.country;
                if (c == null) return;
                int until;
                if (st.MedicalSupplyUntil.TryGetValue(c, out until) && d.turnNumber <= until)
                {
                    __result *= 0.80f;
                }
            }
            catch (Exception ex) { Plugin.Log.LogError("MedicalSupplyLethality patch: " + ex); }
        }
    }
}
