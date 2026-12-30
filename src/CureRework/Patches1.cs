using System;
using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;

namespace CureRework
{
    internal sealed class TurnSnapshot
    {
        public int Turn;
        public int EvoBefore;
        public float ResearchBefore;
        public float AuthorityBefore;
        public Disease.EVaccineProgressStage StageBefore;
        public Dictionary<LocalDisease, float> ComplianceBefore;
    }

    internal static class QuarantineHelper
    {
        public static void Apply(Disease d, LocalDisease ld)
        {
            if (d == null || ld == null) return;
            if (!ld.lockdownAAActive)
            {
                ld.lockdownAAActive = true;
                d.quarantinesActiveCount += 1;
            }
            ld.tempLockdownTimer = (int)(d.lockdownTimerMAX - 3f * ld.lockdownAACount + 1f);
            ld.lockdownAACount += 1f;
            d.SetAACostAdditional(EAbilityType.raise_priority, d.quarantinesActiveCount);
        }
    }

    internal static class UiToast
    {
        public static void Popup(SPDisease d, string title, string message)
        {
            try
            {
                World.instance.popupMessages.Add(new PopupMessage("", new ParameterisedString(title), CGameManager.GetDisplayDate(), new ParameterisedString(message), d));
            }
            catch (Exception ex) { Plugin.Log.LogError("Popup failed: " + ex); }
        }

        public static void News(SPDisease d, string message)
        {
            try
            {
                World.instance.AddNewsItem(new IGame.NewsItem(new ParameterisedString(message), d, null, 3));
            }
            catch (Exception ex) { Plugin.Log.LogError("News failed: " + ex); }
        }
    }

    [HarmonyPatch(typeof(DataImporter), "ImportGenes")]
    public static class ImportGenesPatch
    {
        [HarmonyPostfix]
        private static void Postfix(List<Gene> __result)
        {
            if (__result == null) return;
            try { Plugin.Log.LogInfo("[Loc] ActiveLanguage=" + CLocalisationManager.ActiveLanguage + " isChinese=" + Loc.IsChinese()); } catch { }
            for (int i = 0; i < __result.Count; i++)
            {
                Gene g = __result[i];
                if (g == null || g.id == null) continue;
                bool zh = Loc.IsChinese();
                string newName;
                if (GeneData.Names.TryGetValue(g.id, out newName))
                {
                    string enName;
                    g.geneName = zh ? newName : (GeneData.NamesEn.TryGetValue(g.id, out enName) ? enName : newName);
                    string newDesc;
                    if (GeneData.Descriptions.TryGetValue(g.id, out newDesc))
                    {
                        string enDesc;
                        g.geneDescription = zh ? newDesc : (GeneData.DescriptionsEn.TryGetValue(g.id, out enDesc) ? enDesc : newDesc);
                    }
                }
            }
        }
    }

    [HarmonyPatch(typeof(Disease), "ApplyGene")]
    public static class ApplyGenePatch
    {
        [HarmonyPrefix]
        private static bool Prefix(Disease __instance, Gene gene)
        {
            if (gene == null || gene.id == null || !GeneData.Names.ContainsKey(gene.id)) return true;
            try
            {
                CureState st = CureStates.Get(__instance);
                st.Genes.Add(gene.id);
                // 原版 ApplyGene 末尾有 genes.Add(gene)；prefix 返回 false 会跳过原方法，必须补回，否则控制界面看不到所选团队、存档里也没有基因。
                if (__instance.genes != null && !__instance.genes.Contains(gene)) __instance.genes.Add(gene);
                ApplyOnGene(__instance, st, gene.id);
            }
            catch (Exception ex)
            {
                Plugin.Log.LogError("ApplyGene patch: " + ex);
            }
            return false;
        }

        private static void ApplyOnGene(Disease d, CureState st, string id)
        {
            switch (id)
            {
                case "ethics_watchdog":
                    d.startingAuthority += 0.15f;
                    {
                        Technology skip = d.GetTechnology("Skip_Development");
                        if (skip != null) skip.eventLocked = true;
                    }
                    break;
                case "technical_officer":
                    d.AddFlag(Disease.EGenericDiseaseFlag.GeneStrategicFundraiser);
                    break;
                case "airport_controller":
                    d.AddFlag(Disease.EGenericDiseaseFlag.GeneAirportController);
                    break;
                case "port_controller":
                    d.AddFlag(Disease.EGenericDiseaseFlag.GenePortController);
                    break;
                case "land_border_controller":
                    d.AddFlag(Disease.EGenericDiseaseFlag.GeneLandBorderController);
                    break;
                case "checkpoint_enforcer":
                    d.AddFlag(Disease.EGenericDiseaseFlag.GeneCheckpointEnforcer);
                    break;
                case "quarantine_coordinator":
                    d.AddFlag(Disease.EGenericDiseaseFlag.GeneQuarantineCoordinator);
                    break;
                default:
                    break;
            }
        }
    }

    [HarmonyPatch(typeof(SPDisease), "ApplyCureGenes")]
    public static class ApplyCureGenesPatch
    {
        [HarmonyPostfix]
        private static void Postfix(SPDisease __instance)
        {
            try
            {
                CureState st = CureStates.Get(__instance);
                if (st.CureGenesApplied) return;
                st.CureGenesApplied = true;
                ApplyGlobal(__instance, st);
            }
            catch (Exception ex) { Plugin.Log.LogError("ApplyCureGenes patch: " + ex); }
        }

        private static void ApplyGlobal(SPDisease d, CureState st)
        {
            World w = World.instance;
            if (st.Has("surgeon_general"))
            {
                d.globalInfectiousnessMax -= d.globalInfectiousnessMax * 0.05f;
                if (w != null)
                {
                    for (int i = 0; i < w.countries.Count; i++)
                    {
                        Country c = w.countries[i];
                        if (c.poverty)
                        {
                            LocalDisease ld = d.GetLocalDisease(c);
                            if (ld != null) ld.localInfectivityReductionPerc += 0.05f;
                        }
                    }
                }
            }
            if (st.Has("empathy_trainer"))
            {
                d.contactTracingEffectivenessMod += 0.25f;
                d.airScreeningChance += 0.10f;
                d.seaScreeningChance += 0.10f;
                d.landScreeningChance += 0.10f;
            }
            if (st.Has("strategic_fundraiser"))
            {
                d.globalLethalityMax -= d.globalLethalityMax * 0.05f;
                d.developmentSpeed += 0.10f;
            }
            if (st.Has("molecular_biologist"))
            {
                d.understandingSpeed += 0.10f;
                d.cureRequirementBase *= 0.90f;
            }
            if (st.Has("forensic_epidemiologist"))
            {
                d.developmentSpeed += 0.10f;
                d.medicalCapacityEffectivenessMulti += 0.10f;
            }
            if (st.Has("national_outbreak_analyst"))
            {
                d.lockdownEffectivenessMod += 0.15f;
            }
            if (st.Has("celebrity_scientist"))
            {
                d.globalAirRate *= 0.80f;
                d.globalSeaRate *= 0.80f;
            }
            if (st.Has("medical_coordinator")) d.authLossDeadMulti *= 0.75f;
            if (st.Has("procurement_director")) d.authLossInfMulti *= 0.75f;
            if (st.Has("regulation_enforcer")) st.AidPoints = 1;
            Plugin.Log.LogInfo("ApplyCureGenes done. Genes=" + string.Join(",", st.Genes) + " Aid=" + st.AidPoints);
        }
    }

    [HarmonyPatch(typeof(SPDisease), "GetEvolveCost")]
    public static class GetEvolveCostPatch
    {
        [HarmonyPostfix]
        private static void Postfix(SPDisease __instance, ref int __result)
        {
            try
            {
                CureState st = CureStates.TryGet(__instance);
                if (st != null && st.Has("chaos_engineer") && __result > 0)
                {
                    __result = (int)Math.Floor(__result * 0.9f);
                }
            }
            catch (Exception ex) { Plugin.Log.LogError("GetEvolveCost patch: " + ex); }
        }
    }

    [HarmonyPatch(typeof(Disease), "ApplyEvolveTech")]
    public static class ApplyEvolveTechPatch
    {
        [HarmonyPostfix]
        private static void Postfix(Disease __instance, Technology tech)
        {
            try
            {
                if (tech == null) return;
                CureState st = CureStates.TryGet(__instance);
                if (st != null && st.Has("crisis_manager") && tech.setAuthCensorshipTimer > 0f)
                {
                    __instance.authCensorshipTimer += 30f;
                    Plugin.Log.LogInfo("权威媒体: 威望冻结延长到 " + __instance.authCensorshipTimer);
                }
            }
            catch (Exception ex) { Plugin.Log.LogError("ApplyEvolveTech patch: " + ex); }
        }
    }

    [HarmonyPatch(typeof(SPDisease), "CreateInvestigationTeam")]
    public static class InvestigationTeamPatch
    {
        private static bool _suppress;

        [HarmonyPostfix]
        private static void Postfix(SPDisease __instance)
        {
            try
            {
                if (_suppress) return;
                CureState st = CureStates.TryGet(__instance);
                if (st == null || !st.Has("fast_response_emts")) return;
                if (st.ExtraTeamsGranted) return;
                st.ExtraTeamsGranted = true;
                _suppress = true;
                for (int i = 0; i < 3; i++)
                {
                    __instance.CreateInvestigationTeam();
                }
                Plugin.Log.LogInfo("先锋队: 额外调查员小队 +3，当前队数=" + __instance.vampires.Count);
            }
            catch (Exception ex) { Plugin.Log.LogError("InvestigationTeam patch: " + ex); }
            finally { _suppress = false; }
        }
    }

    [HarmonyPatch(typeof(LocalDisease), "UseRaisePriority")]
    public static class RaisePriorityPatch
    {
        [HarmonyPostfix]
        private static void Postfix(LocalDisease __instance, ActiveAbility aa)
        {
            try
            {
                Disease d = __instance.disease;
                CureState st = CureStates.TryGet(d);
                if (st == null || !st.Has("situation_director")) return;
                Country target = __instance.country;
                if (target == null || target.neighbours == null) return;
                Country best = null;
                float bestPct = 0f;
                foreach (Country n in target.neighbours)
                {
                    if (n == null || n == target) continue;
                    LocalDisease nld = d.GetLocalDisease(n);
                    if (nld == null || nld.lockdownAAActive) continue;
                    float pct = n.infectedPercent;
                    if (pct > bestPct) { bestPct = pct; best = n; }
                }
                if (best == null) return;
                LocalDisease bld = d.GetLocalDisease(best);
                QuarantineHelper.Apply(d, bld);
                Plugin.Log.LogInfo("总指挥: 扩散定向隔离 -> " + best.name + " (" + bestPct + ")");
            }
            catch (Exception ex) { Plugin.Log.LogError("UseRaisePriority patch: " + ex); }
        }
    }

    [HarmonyPatch(typeof(LocalDisease), "GiveEconomicAid")]
    public static class GiveEconomicAidPatch
    {
        [HarmonyPrefix]
        private static void Prefix(LocalDisease __instance, out float __state)
        {
            __state = 0f;
            if (__instance != null) __state = __instance.compliance;
        }

        [HarmonyPostfix]
        private static void Postfix(LocalDisease __instance, float __state)
        {
            try
            {
                CureState st = CureStates.TryGet(__instance.disease);
                if (st == null || !st.Has("economic_forecaster")) return;
                float delta = __instance.compliance - __state;
                if (delta > 0f)
                {
                    __instance.compliance = Mathf.Min(__instance.complianceMAX, __instance.compliance + delta * 0.25f);
                }
            }
            catch (Exception ex) { Plugin.Log.LogError("GiveEconomicAid patch: " + ex); }
        }
    }
}
