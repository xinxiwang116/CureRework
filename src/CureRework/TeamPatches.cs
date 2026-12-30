using System;
using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;

namespace CureRework
{
    /// <summary>先锋队带来的多支调查队：原版只使用 vampires[0]，这里做队伍轮换与空闲队调度。</summary>
    [HarmonyPatch(typeof(IGame), "CreateInvestigationTeamFlight")]
    public static class InvestigationTeamFlightPatch
    {
        private sealed class FlightState
        {
            public Vampire Chosen;
            public Country Source;
        }

        [HarmonyPrefix]
        private static void Prefix(Disease disease, out FlightState __state)
        {
            __state = null;
            try
            {
                if (disease == null || disease.vampires == null || disease.vampires.Count <= 1) return;
                if (!disease.isCure) return;
                List<Vampire> list = disease.vampires;
                int idle = -1;
                for (int i = 0; i < list.Count; i++)
                {
                    if (list[i] != null && list[i].currentCountry != null) { idle = i; break; }
                }
                if (idle < 0) return;
                if (idle > 0)
                {
                    Vampire v = list[idle];
                    list.RemoveAt(idle);
                    list.Insert(0, v);
                }
                __state = new FlightState { Chosen = list[0], Source = list[0].currentCountry };
                Plugin.Log.LogInfo("调查队调度: 选择队伍 id=" + list[0].id + " 从 " + (list[0].currentCountry != null ? list[0].currentCountry.name : "?") + " 出发");
            }
            catch (Exception ex) { Plugin.Log.LogError("InvestigationTeamFlight prefix: " + ex); }
        }

        [HarmonyPostfix]
        private static void Postfix(Disease disease, FlightState __state)
        {
            if (__state == null || __state.Chosen == null) return;
            try
            {
                if (__state.Chosen.currentCountry != null) return;
                List<Vampire> list = disease.vampires;
                if (list == null) return;

                // 出发国还有别的队时，恢复 hasTeam（原版无条件置 false）
                if (__state.Source != null)
                {
                    bool anyRemaining = false;
                    for (int i = 0; i < list.Count; i++)
                    {
                        if (list[i] != null && list[i] != __state.Chosen && list[i].currentCountry == __state.Source) { anyRemaining = true; break; }
                    }
                    if (anyRemaining)
                    {
                        LocalDisease sourceLd = __state.Source.GetLocalDisease(disease);
                        if (sourceLd != null) sourceLd.hasTeam = true;
                    }
                }

                // 已出发的队放队尾；把空闲队移到 [0]，原版 UI 用 vampires[0].currentCountry 判断能否派遣
                list.Remove(__state.Chosen);
                list.Add(__state.Chosen);
                for (int i = 0; i < list.Count; i++)
                {
                    if (list[i] != null && list[i].currentCountry != null)
                    {
                        if (i > 0) { Vampire v = list[i]; list.RemoveAt(i); list.Insert(0, v); }
                        break;
                    }
                }
                Plugin.Log.LogInfo("调查队调度完成: 已出发 id=" + __state.Chosen.id + ", 空闲队伍=" + CountIdle(list));
            }
            catch (Exception ex) { Plugin.Log.LogError("InvestigationTeamFlight postfix: " + ex); }
        }

        private static int CountIdle(List<Vampire> list)
        {
            int n = 0;
            for (int i = 0; i < list.Count; i++) if (list[i] != null && list[i].currentCountry != null) n++;
            return n;
        }
    }

    /// <summary>到站的队把空闲队顶到 vampires[0]，避免原版能力可用性检查卡住。</summary>
    [HarmonyPatch(typeof(Vampire), "AddToCountry")]
    public static class VampireAddToCountryPatch
    {
        [HarmonyPostfix]
        private static void Postfix(Vampire __instance)
        {
            try
            {
                if (__instance == null || __instance.actingDisease == null || !__instance.actingDisease.isCure) return;
                Disease disease = __instance.actingDisease;
                List<Vampire> list = disease.vampires;
                if (list == null || list.Count <= 1) return;
                for (int i = 0; i < list.Count; i++)
                {
                    if (list[i] != null && list[i].currentCountry != null)
                    {
                        if (i > 0) { Vampire v = list[i]; list.RemoveAt(i); list.Insert(0, v); }
                        break;
                    }
                }
            }
            catch (Exception ex) { Plugin.Log.LogError("Vampire AddToCountry postfix: " + ex); }
        }
    }
}
