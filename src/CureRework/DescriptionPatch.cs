using System;
using HarmonyLib;

namespace CureRework
{
    /// <summary>
    /// 权威媒体：假新闻 / 信息审查的威望冻结期 +1 个月，效果已由 ApplyEvolveTech 后缀实现（authCensorshipTimer += 30）。
    /// 这里把科技说明文本中的「1 个月」同步改成「2 个月」，让界面和实际效果一致。
    /// </summary>
    [HarmonyPatch(typeof(Technology), "get_LocalisedDescription")]
    public static class TechDescriptionPatch
    {
        [HarmonyPostfix]
        private static void Postfix(Technology __instance, ref string __result)
        {
            try
            {
                if (__instance == null || string.IsNullOrEmpty(__result)) return;
                if (__instance.id != "Censorship" && __instance.id != "Exploit_Misinformation") return;
                if (CGameManager.localPlayerInfo == null) return;
                Disease d = CGameManager.localPlayerInfo.disease;
                CureState st = CureStates.TryGet(d);
                if (st == null || !st.Has("crisis_manager")) return;
                string t = __result;
                t = t.Replace("1 个月", "2 个月").Replace("1个月", "2个月").Replace("1 個月", "2 個月").Replace("1個月", "2個月");
                t = t.Replace("1 month", "2 months").Replace("1 Month", "2 Months");
                __result = t;
            }
            catch (Exception ex) { Plugin.Log.LogError("TechDescription patch: " + ex); }
        }
    }
}
