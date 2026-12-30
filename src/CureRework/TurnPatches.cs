using System;
using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;

namespace CureRework
{
    [HarmonyPatch(typeof(SPDisease), "GameUpdate_Cure")]
    public static class CureTurnPatch
    {
        [HarmonyPrefix]
        private static void Prefix(SPDisease __instance, out TurnSnapshot __state)
        {
            __state = null;
            CureState st = CureStates.TryGet(__instance);
            if (st == null) return;
            try
            {
                TurnSnapshot snap = new TurnSnapshot();
                snap.Turn = __instance.turnNumber;
                snap.EvoBefore = __instance.evoPoints;
                snap.ResearchBefore = __instance.globalCureResearch;
                snap.AuthorityBefore = __instance.authority;
                snap.StageBefore = __instance.vaccineStage;
                snap.ComplianceBefore = new Dictionary<LocalDisease, float>();
                List<Country> countries = World.instance.countries;
                for (int i = 0; i < countries.Count; i++)
                {
                    LocalDisease ld = __instance.GetLocalDisease(countries[i]);
                    if (ld != null) snap.ComplianceBefore[ld] = ld.compliance;
                }
                __state = snap;
            }
            catch (Exception ex) { Plugin.Log.LogError("CureTurn patch prefix: " + ex); __state = null; }
        }

        [HarmonyPostfix]
        private static void Postfix(SPDisease __instance, TurnSnapshot __state)
        {
            if (__state == null) return;
            CureState st = CureStates.TryGet(__instance);
            if (st == null) return;
            try { RunTurn(__instance, st, __state); }
            catch (Exception ex) { Plugin.Log.LogError("CureTurn patch postfix: " + ex); }
        }

        private static void RunTurn(SPDisease d, CureState st, TurnSnapshot snap)
        {
            int turn = d.turnNumber;
            List<Country> countries = World.instance.countries;

            // ---- climate expiry ----
            List<Country> expired = null;
            foreach (KeyValuePair<Country, int> kv in st.ClimateUntil)
            {
                if (turn > kv.Value)
                {
                    if (expired == null) expired = new List<Country>();
                    expired.Add(kv.Key);
                }
            }
            if (expired != null)
            {
                for (int i = 0; i < expired.Count; i++)
                {
                    Country cc = expired[i];
                    float delta;
                    if (st.ClimateDelta.TryGetValue(cc, out delta))
                    {
                        LocalDisease ld0 = d.GetLocalDisease(cc);
                        if (ld0 != null) ld0.localInfectivityReductionPerc -= delta;
                    }
                    st.ClimateUntil.Remove(cc);
                    st.ClimateDelta.Remove(cc);
                }
            }

            // ---- 通用事件窗口到期 ----
            ExpireCountryWindow(st.LongPreparedUntil, turn);
            ExpireCountryWindow(st.PressuredUntil, turn);
            ExpireCountryWindow(st.MedicalSupplyUntil, turn);
            if (st.PreparedInfectivityUntil.Count > 0)
            {
                List<Country> pexp = null;
                foreach (KeyValuePair<Country, int> kv in st.PreparedInfectivityUntil)
                {
                    if (turn > kv.Value) { if (pexp == null) pexp = new List<Country>(); pexp.Add(kv.Key); }
                }
                if (pexp != null)
                {
                    for (int i = 0; i < pexp.Count; i++)
                    {
                        Country cc = pexp[i];
                        LocalDisease ldx = d.GetLocalDisease(cc);
                        if (ldx != null) ldx.localInfectivityReductionPerc -= 0.10f;
                        st.PreparedInfectivityUntil.Remove(cc);
                    }
                }
            }

            if (st.TrialDrugUntil.Count > 0)
            {
                List<Country> texp = null;
                foreach (KeyValuePair<Country, int> kv in st.TrialDrugUntil)
                {
                    if (turn > kv.Value) { if (texp == null) texp = new List<Country>(); texp.Add(kv.Key); }
                }
                if (texp != null)
                {
                    for (int i = 0; i < texp.Count; i++)
                    {
                        Country cc = texp[i];
                        LocalDisease ldx = d.GetLocalDisease(cc);
                        if (ldx != null) ldx.localInfectivityReductionPerc -= 0.20f;
                        st.TrialDrugUntil.Remove(cc);
                    }
                }
            }

            // ---- compliance scaling ----
            bool notice = st.Has("outreach_coordinator");
            bool authorityFigure = st.Has("national_outbreak_analyst");
            float globalFactor = 1f;
            if (notice) globalFactor *= 0.75f;
            if (authorityFigure) globalFactor *= 0.80f;
            if (turn <= st.LockdownUnrestUntil) globalFactor *= 0.80f;
            if (turn <= st.PartyUntil) globalFactor *= 0.85f;
            if (turn <= st.DebunkUntil) globalFactor *= 0.80f;
            bool anyCountryWindow = st.LongPreparedUntil.Count > 0 || st.PressuredUntil.Count > 0;
            if (globalFactor < 1f || anyCountryWindow)
            {
                foreach (KeyValuePair<LocalDisease, float> kv in snap.ComplianceBefore)
                {
                    LocalDisease ld = kv.Key;
                    float before = kv.Value;
                    float now = ld.compliance;
                    if (now < before)
                    {
                        float factor = globalFactor;
                        if (ld.country != null)
                        {
                            if (st.LongPreparedUntil.ContainsKey(ld.country)) factor *= 0.70f; // 长期准备
                            if (st.PressuredUntil.ContainsKey(ld.country)) factor *= 0.80f;   // 总部施压
                        }
                        if (factor < 1f) ld.compliance = before - (before - now) * factor;
                    }
                }
            }
            if (notice && !st.NoticeApplied)
            {
                st.NoticeApplied = true;
                for (int i = 0; i < countries.Count; i++)
                {
                    LocalDisease ld = d.GetLocalDisease(countries[i]);
                    if (ld != null) ld.compliance = Mathf.Min(ld.complianceMAX, ld.compliance + 0.10f * ld.complianceMAX);
                }
            }

            // ---- resource income ----
            int gained = d.evoPoints - snap.EvoBefore;
            if (gained > 0)
            {
                int bonus = 0;
                if (st.Has("economic_forecaster")) bonus += (int)Math.Round(gained * 0.20);
                if (st.Has("technical_officer"))
                {
                    Country hq = d.hqCountry;
                    if (hq != null && hq.infectedPercent > 0f) bonus += (int)Math.Round(gained * 0.25);
                }
                if (bonus > 0) d.evoPoints += bonus;
            }

            // ---- research speed ----
            float rGain = d.globalCureResearch - snap.ResearchBefore;
            if (rGain > 0f)
            {
                float pct = 0f;
                if (turn <= st.OvertimeUntil) pct += 0.15f;
                if (turn <= st.AiUntil) pct += 0.20f;
                if (d.totalHealthyRecovered > d.totalInfected) pct += 0.20f;
                if (pct > 0f) d.globalCureResearch += rGain * pct;
            }

            // ---- stage transitions & extra rules ----
            Disease.EVaccineProgressStage stage = d.vaccineStage;
            if (snap.StageBefore == Disease.EVaccineProgressStage.VACCINE_DEVELOPMENT
                && stage == Disease.EVaccineProgressStage.VACCINE_MANUFACTURE)
            {
                d.authority = Mathf.Min(1f, d.authority + 0.15f);
                st.ProductionNoLoss = true;   // 研发成功后即锁住威望
                d.cureFlag = true;            // 研发成功即开始投放：边生产边分发
                UiToast.News(d, Loc.T("解药研发完成，威望值恢复", "Cure research complete — authority restored"));
                Plugin.Log.LogInfo("规则: 解药研发完成 -> 威望 +15；威望不再下降；边生产边分发");
            }
            if (snap.StageBefore != Disease.EVaccineProgressStage.VACCINE_RELEASE
                && stage == Disease.EVaccineProgressStage.VACCINE_RELEASE)
            {
                // 研发成功时已 cureFlag=true（边生产边分发），生产完即分发完：不再等分发阶段
                Plugin.Log.LogInfo("规则: 生产完成 -> 分发完成");
            }
            if (st.ProductionNoLoss && d.authority < snap.AuthorityBefore)
            {
                d.authority = snap.AuthorityBefore;
            }
            for (int i = 0; i < countries.Count; i++)
            {
                Country c = countries[i];
                LocalDisease ld = d.GetLocalDisease(c);
                if (ld == null) continue;
                if (!st.RecoveredAwarded.Contains(c) && c.healthyRecoveredPopulation > 0 && ld.infectedPercent <= 0f)
                {
                    st.RecoveredAwarded.Add(c);
                    d.authority = Mathf.Min(1f, d.authority + 0.03f);
                    Plugin.Log.LogInfo("规则: " + c.name + " 全愈 -> 威望 +3 (count=" + st.RecoveredAwarded.Count + ")");
                }
            }

            // ---- aid points ----
            int aidInterval = st.Has("regulation_enforcer") ? 3 : 5;
            int aidCap = st.Has("regulation_enforcer") ? 7 : 5;
            if (turn > 0 && turn % aidInterval == 0 && st.AidPoints < aidCap) st.AidPoints += 1;

            // ---- 自我隔离 ----
            if (st.Has("local_outbreak_analyst"))
            {
                for (int i = 0; i < countries.Count; i++)
                {
                    Country c = countries[i];
                    LocalDisease ld = d.GetLocalDisease(c);
                    if (ld == null) continue;
                    if (ld.infectedPercent > 0.3333f && !st.SelfLocked.Contains(c) && !ld.lockdownAAActive)
                    {
                        st.SelfLocked.Add(c);
                        QuarantineHelper.Apply(d, ld);
                        Plugin.Log.LogInfo("自我隔离: " + c.name + " (" + ld.infectedPercent + ")");
                    }
                }
            }

            // ---- 忧患意识 aid part ----
            if (st.Has("quarantine_coordinator"))
            {
                for (int i = 0; i < countries.Count; i++)
                {
                    Country c = countries[i];
                    if (st.NeighbourAided.Contains(c)) continue;
                    bool neighborInfected = false;
                    if (c.neighbours != null)
                    {
                        foreach (Country n in c.neighbours)
                        {
                            if (n != null && n.infectedPercent > 0f) { neighborInfected = true; break; }
                        }
                    }
                    if (!neighborInfected) continue;
                    st.NeighbourAided.Add(c);
                    LocalDisease ld = d.GetLocalDisease(c);
                    if (ld != null) ld.compliance = Mathf.Min(ld.complianceMAX, ld.compliance + 0.10f * ld.complianceMAX);
                    Plugin.Log.LogInfo("忧患意识: 援助 " + c.name);
                }
            }

            // ---- 采购部门成员: extra bubble ----
            if (st.Has("disaster_manager") && turn > 5 && turn % 4 == 0 && d.infectedCountries.Count > 0)
            {
                Country c = d.infectedCountries[UnityEngine.Random.Range(0, d.infectedCountries.Count)];
                LocalDisease ld = d.GetLocalDisease(c);
                if (ld != null && ld.mColoredBubble == Country.EGenericCountryFlag.None)
                {
                    ld.SpawnColoredBubble(Country.EGenericCountryFlag.RedBubble);
                    Plugin.Log.LogInfo("采购部门成员: 额外资源气泡 @ " + c.name);
                }
            }

            RunEvents(d, st, snap);
        }

        private static void RunEvents(SPDisease d, CureState st, TurnSnapshot snap)
        {
            int turn = d.turnNumber;

            // 1) 国际援助事件
            if (turn >= st.NextAidEventTurn && st.AidPoints >= 1
                && d.vaccineStage != Disease.EVaccineProgressStage.VACCINE_RELEASE)
            {
                Technology tech = PickAidTech(d);
                if (tech != null)
                {
                    st.AidPoints -= 1;
                    st.NextAidEventTurn = turn + (turn <= st.ChinaSpeedUntil ? 5 : 10);
                    string tname = CLocalisationManager.GetText(tech.name);
                    d.EvolveTech(tech, true);
                    string msg = Loc.T("国际援助事件：国际社会随机援助了一个项目——「", "International Aid: the world community randomly donated a project — \"") + tname + Loc.T("」（免费获得）。", "\" (obtained for free).");
                    if (st.Has("economic_forecaster")) { d.evoPoints += 2; msg += Loc.T(" 后勤部门额外提供 2 资源。", " Logistic Department provided 2 extra resources."); }
                    if (st.Has("regulation_enforcer")) { st.AidPoints = Math.Min(7, st.AidPoints + 1); msg += Loc.T(" 国际援助额外 +1 点。", " International Aid gave +1 extra point."); }
                    UiToast.Popup(d, Loc.T("国际援助事件", "International Aid Event"), msg);
                    UiToast.News(d, Loc.T("国际援助事件：随机援助「", "International Aid: random aid \"") + tname + Loc.T("」", "\""));
                    Plugin.Log.LogInfo("事件 国际援助: " + tech.id);
                }
            }

            // 2) 加班事件
            if (d.vaccineStage == Disease.EVaccineProgressStage.VACCINE_DEVELOPMENT
                && turn >= st.NextOvertimeTurn && UnityEngine.Random.Range(0, 100) < 25)
            {
                st.NextOvertimeTurn = turn + 20;
                st.OvertimeUntil = turn + 7;
                UiToast.Popup(d, Loc.T("加班事件", "Overtime Event"), Loc.T("实验室加班加点：接下来 7 天解药研发速度 +15%。", "Lab overtime: cure research speed +15% for the next 7 days."));
                UiToast.News(d, Loc.T("加班事件：研发团队加班，研发效率提升", "Overtime: research team works extra hours — research efficiency up"));
                Plugin.Log.LogInfo("事件 加班 @ " + turn);
            }

            // 3) AI 参与研发解药事件
            if (d.vaccineStage == Disease.EVaccineProgressStage.VACCINE_DEVELOPMENT
                && turn >= st.NextAiTurn && UnityEngine.Random.Range(0, 100) < 20)
            {
                st.NextAiTurn = turn + 25;
                st.AiUntil = turn + 7;
                UiToast.Popup(d, Loc.T("AI 参与研发解药事件", "AI Research Event"), Loc.T("AI 加入解药研发：接下来 7 天解药研发速度 +20%。", "AI joins the cure research: cure research speed +20% for the next 7 days."));
                UiToast.News(d, Loc.T("AI 参与研发解药事件：研发效率提升", "AI Research: research efficiency up"));
                Plugin.Log.LogInfo("事件 AI参与研发 @ " + turn);
            }

            // 4) 网络游戏数量增加事件
            if (turn >= st.NextGamesTurn)
            {
                bool anyLockdown = false;
                List<Country> countries = World.instance.countries;
                for (int i = 0; i < countries.Count; i++)
                {
                    LocalDisease ld = d.GetLocalDisease(countries[i]);
                    if (ld != null && ld.lockdownAAActive) { anyLockdown = true; break; }
                }
                if (anyLockdown)
                {
                    if (UnityEngine.Random.Range(0, 100) < 25)
                    {
                        st.NextGamesTurn = turn + 15;
                        st.LockdownUnrestUntil = turn + 10;
                        for (int i = 0; i < countries.Count; i++)
                        {
                            LocalDisease ld = d.GetLocalDisease(countries[i]);
                            if (ld != null) ld.compliance = Mathf.Min(ld.complianceMAX, ld.compliance + 0.10f * ld.complianceMAX);
                        }
                        UiToast.Popup(d, Loc.T("网络游戏数量增加事件", "Online Games Event"), Loc.T("大家沉迷网络游戏：所有地区逆反度 −10%，接下来 10 天封锁造成的逆反增长 −20%。", "Everyone is hooked on online games: Non-Compliance in all regions −10%, and lockdown Non-Compliance growth −20% for the next 10 days."));
                        UiToast.News(d, Loc.T("网络游戏数量增加事件：封锁逆反下降", "Online Games: lockdown Non-Compliance down"));
                        Plugin.Log.LogInfo("事件 网络游戏数量增加 @ " + turn);
                    }
                }
                else
                {
                    st.NextGamesTurn = turn + 3;
                }
            }

            // 5) 地区气候变化事件
            if (turn >= st.NextClimateTurn && UnityEngine.Random.Range(0, 100) < 30
                && d.infectedCountries != null && d.infectedCountries.Count > 0)
            {
                Country c = d.infectedCountries[UnityEngine.Random.Range(0, d.infectedCountries.Count)];
                LocalDisease ld = d.GetLocalDisease(c);
                if (ld != null)
                {
                    st.NextClimateTurn = turn + 20;
                    float delta = UnityEngine.Random.Range(0, 100) < 50 ? 0.20f : -0.20f;
                    ld.localInfectivityReductionPerc += delta;
                    st.ClimateUntil[c] = turn + 10;
                    st.ClimateDelta[c] = delta;
                    string kind = delta > 0 ? Loc.T("寒潮（感染率 −20%）", "cold snap (infection rate −20%)") : Loc.T("热浪（感染率 +20%）", "heatwave (infection rate +20%)");
                    string cn = Loc.CountryName(c);
                    UiToast.Popup(d, Loc.T("地区气候变化事件", "Regional Climate Event"), cn + Loc.T(" 出现", " is hit by a ") + kind + Loc.T("，持续 10 天。", " for 10 days."));
                    UiToast.News(d, Loc.T("地区气候变化事件：", "Regional Climate: ") + cn + Loc.T(" 感染率受影响", " — infection rate affected"));
                    Plugin.Log.LogInfo("事件 地区气候变化 @ " + c.name + " delta=" + delta);
                }
            }

            // 6) 长期准备事件：某国人民已经做好长期准备（中国则是政府已经做好长期准备）
            if (turn >= st.NextPrepareTurn && UnityEngine.Random.Range(0, 100) < 25
                && d.infectedCountries != null && d.infectedCountries.Count > 0)
            {
                st.NextPrepareTurn = turn + 20;
                Country pc = d.infectedCountries[UnityEngine.Random.Range(0, d.infectedCountries.Count)];
                LocalDisease pld = d.GetLocalDisease(pc);
                if (pld != null)
                {
                    pld.compliance = Mathf.Min(pld.complianceMAX, pld.compliance + 0.10f * pld.complianceMAX);
                    st.LongPreparedUntil[pc] = turn + 10;
                    if (pc.id == "china")
                    {
                        // 中国政府已做好长期准备：额外效果
                        pld.compliance = Mathf.Min(pld.complianceMAX, pld.compliance + 0.10f * pld.complianceMAX);
                        pld.localInfectivityReductionPerc += 0.10f;
                        st.PreparedInfectivityUntil[pc] = turn + 10;
                        UiToast.Popup(d, Loc.T("长期准备事件", "Long-Term Preparation Event"), Loc.T("中国政府已经做好长期准备：立即 +20% 依从度，10 天内当地逆反度增长 −30%，本地感染率 −10%。", "The Chinese government is prepared for the long haul: compliance +20% now, Non-Compliance growth −30% for 10 days, local infection rate −10%."));
                        UiToast.News(d, Loc.T("长期准备事件：中国政府已做好长期准备", "Long-Term Preparation: the Chinese government is ready"));
                        Plugin.Log.LogInfo("事件 长期准备 @ 中国（政府版）");
                    }
                    else
                    {
                        string pcn = Loc.CountryName(pc);
                        UiToast.Popup(d, Loc.T("长期准备事件", "Long-Term Preparation Event"), Loc.T(pcn + "人民已经做好长期准备：立即 +10% 依从度，10 天内当地逆反度增长 −30%。", "The people of " + pcn + " are prepared for the long haul: compliance +10% now, Non-Compliance growth −30% for 10 days."));
                        UiToast.News(d, Loc.T("长期准备事件：" + pcn + " 人民做好长期准备", "Long-Term Preparation: " + pcn + " is ready"));
                        Plugin.Log.LogInfo("事件 长期准备 @ " + pc.name);
                    }
                }
            }

            // 7) 总部施压事件：总部所在国家向其他国家施压，令其配合活动
            if (turn >= st.NextPressureTurn && UnityEngine.Random.Range(0, 100) < 25 && d.hqCountry != null)
            {
                st.NextPressureTurn = turn + 25;
                List<Country> pool = new List<Country>();
                List<Country> allC = World.instance.countries;
                for (int i = 0; i < allC.Count; i++)
                {
                    Country c = allC[i];
                    if (c != null && c != d.hqCountry && c.infectedPercent > 0f) pool.Add(c);
                }
                if (pool.Count < 2)
                {
                    pool.Clear();
                    for (int i = 0; i < allC.Count; i++)
                    {
                        Country c = allC[i];
                        if (c != null && c != d.hqCountry) pool.Add(c);
                    }
                }
                List<Country> picked = new List<Country>();
                for (int k = 0; k < 2 && pool.Count > 0; k++)
                {
                    int idx = UnityEngine.Random.Range(0, pool.Count);
                    picked.Add(pool[idx]);
                    pool.RemoveAt(idx);
                }
                if (picked.Count > 0)
                {
                    string pnames = "";
                    for (int k = 0; k < picked.Count; k++)
                    {
                        Country c = picked[k];
                        LocalDisease ldp = d.GetLocalDisease(c);
                        if (ldp != null) ldp.compliance = Mathf.Min(ldp.complianceMAX, ldp.compliance + 0.15f * ldp.complianceMAX);
                        st.PressuredUntil[c] = turn + 10;
                        pnames += (k == 0 ? "" : Loc.T("、", ", ")) + Loc.CountryName(c);
                    }
                    string hqn = Loc.CountryName(d.hqCountry);
                    UiToast.Popup(d, Loc.T("总部施压事件", "HQ Pressure Event"), Loc.T(hqn + " 向 " + pnames + " 施压，令其配合我方行动：立即 +15% 依从度，10 天内当地逆反度增长 −20%。", hqn + " pressures " + pnames + " to cooperate: compliance +15% now, Non-Compliance growth −20% for 10 days."));
                    UiToast.News(d, Loc.T("总部施压事件：" + hqn + " 向 " + pnames + " 施压", "HQ Pressure: " + hqn + " pressures " + pnames));
                    Plugin.Log.LogInfo("事件 总部施压 @ " + d.hqCountry.name + " -> " + pnames);
                }
                else st.NextPressureTurn = turn + 5;
            }

            // 8) 各国共产党党员协助控制疫情
            if (turn >= st.NextPartyTurn && UnityEngine.Random.Range(0, 100) < 20)
            {
                st.NextPartyTurn = turn + 25;
                st.PartyUntil = turn + 10;
                List<Country> allParty = World.instance.countries;
                for (int i = 0; i < allParty.Count; i++)
                {
                    LocalDisease ld = d.GetLocalDisease(allParty[i]);
                    if (ld != null) ld.compliance = Mathf.Min(ld.complianceMAX, ld.compliance + 0.05f * ld.complianceMAX);
                }
                UiToast.Popup(d, Loc.T("党员协助事件", "Party Members Event"), Loc.T("各国共产党党员协助控制疫情：所有地区立即 +5% 依从度，10 天内逆反度增长 −15%。", "Communist Party members worldwide help control the outbreak: compliance +5% in all regions now, Non-Compliance growth −15% for 10 days."));
                UiToast.News(d, Loc.T("党员协助事件：各国共产党党员协助控制疫情", "Party Members: Communist Party members help fight the outbreak"));
                Plugin.Log.LogInfo("事件 党员协助 @ " + turn);
            }

            // 9) 中国向疫情严重国家运送医疗物资，减少当地病死率
            if (turn >= st.NextMedicalSupplyTurn && UnityEngine.Random.Range(0, 100) < 30
                && d.infectedCountries != null && d.infectedCountries.Count > 0)
            {
                st.NextMedicalSupplyTurn = turn + 20;
                List<Country> sorted = new List<Country>(d.infectedCountries);
                sorted.Sort((a, b) => b.infectedPercent.CompareTo(a.infectedPercent));
                int take = Mathf.Min(3, sorted.Count);
                string mnames = "";
                for (int i = 0; i < take; i++)
                {
                    Country c = sorted[i];
                    st.MedicalSupplyUntil[c] = turn + 10;
                    mnames += (i == 0 ? "" : Loc.T("、", ", ")) + Loc.CountryName(c);
                }
                UiToast.Popup(d, Loc.T("中国医疗物资事件", "China Medical Supplies Event"), Loc.T("中国向疫情严重的国家运送医疗物资：" + mnames + "，10 天内当地病死率 −20%。", "China ships medical supplies to hard-hit countries: " + mnames + " — local fatality rate −20% for 10 days."));
                UiToast.News(d, Loc.T("中国医疗物资事件：向 " + mnames + " 运送医疗物资", "China Medical Supplies: supplies sent to " + mnames));
                Plugin.Log.LogInfo("事件 中国医疗物资 @ " + mnames);
            }

            // 10) 试用药事件：向疫区运输试用药，控制疫情
            if (turn >= st.NextTrialDrugTurn && UnityEngine.Random.Range(0, 100) < 30
                && d.infectedCountries != null && d.infectedCountries.Count > 0)
            {
                st.NextTrialDrugTurn = turn + 25;
                List<Country> tsorted = new List<Country>(d.infectedCountries);
                tsorted.Sort((a, b) => b.infectedPercent.CompareTo(a.infectedPercent));
                int ttake = Mathf.Min(2, tsorted.Count);
                string tnames = "";
                for (int i = 0; i < ttake; i++)
                {
                    Country c = tsorted[i];
                    LocalDisease tld = d.GetLocalDisease(c);
                    if (tld != null) tld.localInfectivityReductionPerc += 0.20f;
                    st.TrialDrugUntil[c] = turn + 10;
                    tnames += (i == 0 ? "" : Loc.T("、", ", ")) + Loc.CountryName(c);
                }
                UiToast.Popup(d, Loc.T("试用药事件", "Trial Drug Event"), Loc.T("向疫区运输试用药：" + tnames + " 10 天内当地感染率 −20%。", "Trial drugs shipped to outbreak areas: " + tnames + " — local infection rate −20% for 10 days."));
                UiToast.News(d, Loc.T("试用药事件：向 " + tnames + " 运输试用药", "Trial Drug: trial drugs sent to " + tnames));
                Plugin.Log.LogInfo("事件 试用药 @ " + tnames);
            }

            // 11) 中国速度事件：中国生产线全力生产医疗器件，援助事件频率上升
            if (turn >= st.NextChinaSpeedTurn && UnityEngine.Random.Range(0, 100) < 20)
            {
                st.NextChinaSpeedTurn = turn + 30;
                st.ChinaSpeedUntil = turn + 15;
                if (st.NextAidEventTurn > turn + 5) st.NextAidEventTurn = turn + 5;
                UiToast.Popup(d, Loc.T("中国速度事件", "China Speed Event"), Loc.T("中国生产线全力生产医疗器件：接下来 15 天「国际援助事件」间隔 10 天 → 5 天。", "Chinese production lines run at full capacity: International Aid Event interval 10 days → 5 days for the next 15 days."));
                UiToast.News(d, Loc.T("中国速度事件：医疗器件生产线全开，国际援助更频繁", "China Speed: production lines at full tilt — more frequent international aid"));
                Plugin.Log.LogInfo("事件 中国速度 @ " + turn + " (至 " + st.ChinaSpeedUntil + ")");
            }

            // 12) 处决贪官事件：获得资源，增加威望
            if (turn >= st.NextExecuteCorruptTurn && UnityEngine.Random.Range(0, 100) < 20)
            {
                st.NextExecuteCorruptTurn = turn + 25;
                d.evoPoints += 5;
                d.authority = Mathf.Min(1f, d.authority + 0.05f);
                UiToast.Popup(d, Loc.T("处决贪官事件", "Corrupt Officials Event"), Loc.T("处决贪官：获得 5 资源，威望 +5%。", "Corrupt officials executed: gain 5 resources, authority +5%."));
                UiToast.News(d, Loc.T("处决贪官事件：没收赃款，威信提升", "Corrupt Officials Executed: confiscated funds boost authority"));
                Plugin.Log.LogInfo("事件 处决贪官 @ " + turn + " (资源 +5, 威望 +5%)");
            }

            // 13) 辟谣事件：粉碎谣言，减少逆反
            if (turn >= st.NextDebunkTurn && UnityEngine.Random.Range(0, 100) < 25)
            {
                st.NextDebunkTurn = turn + 20;
                st.DebunkUntil = turn + 10;
                for (int i = 0; i < World.instance.countries.Count; i++)
                {
                    LocalDisease ld = d.GetLocalDisease(World.instance.countries[i]);
                    if (ld != null) ld.compliance = Mathf.Min(ld.complianceMAX, ld.compliance + 0.10f * ld.complianceMAX);
                }
                UiToast.Popup(d, Loc.T("辟谣事件", "Debunk Rumors Event"), Loc.T("粉碎谣言：所有地区立即 +10% 依从度，10 天内逆反度增长 −20%。", "Rumors debunked: compliance +10% in all regions now, Non-Compliance growth −20% for 10 days."));
                UiToast.News(d, Loc.T("辟谣事件：粉碎谣言，减少逆反", "Debunk Rumors: rumors quashed, Non-Compliance down"));
                Plugin.Log.LogInfo("事件 辟谣 @ " + turn);
            }

            // 14) 铁拳出击事件：对恐怖组织打击，增加威望，降低逆反
            if (turn >= st.NextIronFistTurn && UnityEngine.Random.Range(0, 100) < 20)
            {
                st.NextIronFistTurn = turn + 25;
                d.authority = Mathf.Min(1f, d.authority + 0.08f);
                for (int i = 0; i < World.instance.countries.Count; i++)
                {
                    LocalDisease ld = d.GetLocalDisease(World.instance.countries[i]);
                    if (ld != null) ld.compliance = Mathf.Min(ld.complianceMAX, ld.compliance + 0.10f * ld.complianceMAX);
                }
                UiToast.Popup(d, Loc.T("铁拳出击事件", "Iron Fist Event"), Loc.T("铁拳出击，打击恐怖组织：威望 +8%，所有地区 +10% 依从度。", "Iron fist strikes terrorist groups: authority +8%, compliance +10% in all regions."));
                UiToast.News(d, Loc.T("铁拳出击事件：打击恐怖组织，威望上升", "Iron Fist: terrorist groups struck, authority rises"));
                Plugin.Log.LogInfo("事件 铁拳出击 @ " + turn);
            }
        }

        private static void ExpireCountryWindow(Dictionary<Country, int> dict, int turn)
        {
            if (dict.Count == 0) return;
            List<Country> expired = null;
            foreach (KeyValuePair<Country, int> kv in dict)
            {
                if (turn > kv.Value) { if (expired == null) expired = new List<Country>(); expired.Add(kv.Key); }
            }
            if (expired != null)
            {
                for (int i = 0; i < expired.Count; i++) dict.Remove(expired[i]);
            }
        }

        private static Technology PickAidTech(SPDisease d)
        {
            List<Technology> candidates = new List<Technology>();
            List<Technology> focused = new List<Technology>();
            CureState st = CureStates.TryGet(d);
            string focus = st != null ? st.AidFocus : "";
            if (d.technologies == null) return null;
            for (int i = 0; i < d.technologies.Count; i++)
            {
                Technology t = d.technologies[i];
                if (t == null || string.IsNullOrEmpty(t.id)) continue;
                if (d.IsTechEvolved(t)) continue;
                if (t.eventLocked) continue;
                if (!d.CanEvolve(t)) continue;
                candidates.Add(t);
                if (!string.IsNullOrEmpty(focus) && t.gridType.ToString() == focus) focused.Add(t);
            }
            List<Technology> pool = focused.Count > 0 ? focused : candidates;
            if (pool.Count == 0) return null;
            return pool[UnityEngine.Random.Range(0, pool.Count)];
        }
    }
}
