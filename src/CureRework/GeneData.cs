using System.Collections.Generic;

namespace CureRework
{
    internal static class GeneData
    {
        public static readonly Dictionary<string, string> Names = new Dictionary<string, string>
        {
            { "fast_response_emts", "先锋队" },
            { "situation_director", "总指挥" },
            { "economic_forecaster", "后勤部门" },
            { "outreach_coordinator", "官方通知" },
            { "crisis_manager", "权威媒体" },
            { "surgeon_general", "世卫组织" },
            { "empathy_trainer", "AI 边境审查追踪" },
            { "regulation_enforcer", "国际援助" },
            { "technical_officer", "战略募资者" },
            { "strategic_fundraiser", "医疗器械生产商" },
            { "ethics_watchdog", "安全监察员" },
            { "chaos_engineer", "节流" },
            { "medical_coordinator", "医疗队员" },
            { "disaster_manager", "采购部门成员" },
            { "procurement_director", "志愿者" },
            { "checkpoint_enforcer", "边境军队" },
            { "quarantine_coordinator", "忧患意识" },
            { "local_outbreak_analyst", "自我隔离" },
            { "national_outbreak_analyst", "权威人士" },
            { "celebrity_scientist", "安全交易" },
            { "airport_controller", "机场管理员" },
            { "port_controller", "港口管理员" },
            { "land_border_controller", "哨卡" },
            { "molecular_biologist", "基因分析师" },
            { "forensic_epidemiologist", "流行病学家" }
        };

        public static readonly Dictionary<string, string> Descriptions = new Dictionary<string, string>
        {
            { "fast_response_emts", "增加实地调查员数量：可部署的实地调查员小队 +3（共 4 支）。" },
            { "situation_director", "扩散定向隔离地区：施放「定向隔离」时，同时把感染最重的 1 个相邻地区也纳入定向隔离（不额外消耗资源）。" },
            { "economic_forecaster", "加快资源调度和加大支援力度：每日资源收入 +20%；「定向经济援助」的逆反恢复效果 +25%。" },
            { "outreach_coordinator", "降低逆反与依从风险增长：所有地区逆反度立即 −10%；逆反度每回合增长 −25%。" },
            { "crisis_manager", "增加威望值冻结时间：「假新闻」「信息审查」造成的威望值冻结期 +1 个月。" },
            { "surgeon_general", "减少全球感染率，贫困地区效力增加：全球感染率 −5%；贫困地区额外再 −5%。" },
            { "empathy_trainer", "增强感染地区人员追踪和检测外来人员：接触追踪效果 +25%；空/海/陆入境筛查概率各 +10%。" },
            { "regulation_enforcer", "增加国际援助资源：国际援助点上限 +2，获得速度 +50%，开局 +1 点。" },
            { "technical_officer", "总部资源收集加成；总部感染后加快其他感染地区资源收集：总部未感染时收入 ×1.5；总部感染后所有感染地区资源收入 ×1.25。" },
            { "strategic_fundraiser", "全球死亡率减少，治愈率增加：全球病死率 −5%；解药研发速度 +10%。" },
            { "ethics_watchdog", "增加开局威望但不能绕过安全检查：开局威望 +15；「绕过安全检查」永久不可用。" },
            { "chaos_engineer", "减少项目成本：所有计划项目成本 −10%。" },
            { "medical_coordinator", "减少死亡降低的威望值：死亡病例造成的威望损失 −25%。" },
            { "disaster_manager", "增加资源气泡：每 4 天额外生成 1 个可点击的资源气泡。" },
            { "procurement_director", "减少恐慌降低的威望值：感染/恐慌造成的威望损失 −25%。" },
            { "checkpoint_enforcer", "边境军队：隔离措施不会自动解除。" },
            { "quarantine_coordinator", "忧患意识：相邻地区感染后，当地政府自行启用隔离措施，并向相邻地区提供一次经济援助（逆反 −10%）。" },
            { "local_outbreak_analyst", "自我隔离：境内感染率超过 1/3 时，当地政府自行进入封锁。" },
            { "national_outbreak_analyst", "隔离措施效力 +15%；隔离措施造成的逆反 −20%。" },
            { "celebrity_scientist", "减少和感染地区的交易量：感染地区的空路、海路传播概率各 −20%。" },
            { "airport_controller", "减少飞机感染率：空路传播概率 −15%。" },
            { "port_controller", "减少船只感染率：海路传播概率 −15%。" },
            { "land_border_controller", "减少陆地传播：陆路传播概率 −15%。" },
            { "molecular_biologist", "加快分析并减少病原体解药需求：病原体分析速度 +10%；解药需求 −10%。" },
            { "forensic_epidemiologist", "加快解药研发并增加反应效力：解药研发速度 +10%；反应类项目效果 +10%。" }
        };

        public static readonly Dictionary<string, string> NamesEn = new Dictionary<string, string>
        {
            { "fast_response_emts", "Vanguard" },
            { "situation_director", "Commander" },
            { "economic_forecaster", "Logistics Department" },
            { "outreach_coordinator", "Official Notice" },
            { "crisis_manager", "Authoritative Media" },
            { "surgeon_general", "WHO" },
            { "empathy_trainer", "AI Border Tracing" },
            { "regulation_enforcer", "International Aid" },
            { "technical_officer", "Strategic Fundraiser" },
            { "strategic_fundraiser", "Medical Device Manufacturer" },
            { "ethics_watchdog", "Safety Inspector" },
            { "chaos_engineer", "Cost Cutting" },
            { "medical_coordinator", "Medical Team Member" },
            { "disaster_manager", "Procurement Staff" },
            { "procurement_director", "Volunteer" },
            { "checkpoint_enforcer", "Border Army" },
            { "quarantine_coordinator", "Preparedness" },
            { "local_outbreak_analyst", "Self-Quarantine" },
            { "national_outbreak_analyst", "Authority Figure" },
            { "celebrity_scientist", "Safe Trade" },
            { "airport_controller", "Airport Admin" },
            { "port_controller", "Port Admin" },
            { "land_border_controller", "Checkpoint" },
            { "molecular_biologist", "Genetic Analyst" },
            { "forensic_epidemiologist", "Epidemiologist" }
        };

        public static readonly Dictionary<string, string> DescriptionsEn = new Dictionary<string, string>
        {
            { "fast_response_emts", "More field investigators: +3 deployable field investigation teams (4 in total)." },
            { "situation_director", "Spread targeted quarantine: when you use Targeted Quarantine, also quarantine the adjacent country with the highest infection (no extra cost)." },
            { "economic_forecaster", "Faster resource allocation and stronger support: daily resource income +20%; Targeted Economic Aid compliance recovery +25%." },
            { "outreach_coordinator", "Lower Non-Compliance and compliance risk growth: Non-Compliance in all regions immediately −10%; Non-Compliance growth per turn −25%." },
            { "crisis_manager", "Longer authority freeze: Fake News and Censorship authority freeze +1 month." },
            { "surgeon_general", "Lower global infection rate, stronger in poor countries: global infection rate −5%; poor countries an extra −5%." },
            { "empathy_trainer", "Stronger contact tracing and inbound screening: contact tracing effectiveness +25%; air/sea/land screening chance +10% each." },
            { "regulation_enforcer", "More international aid resources: International Aid Points cap +2, gain speed +50%, start with +1 point." },
            { "technical_officer", "HQ resource bonus: ×1.5 income while HQ is uninfected; after HQ is infected, all infected regions' resource income ×1.25." },
            { "strategic_fundraiser", "Lower global fatality and faster cure: global fatality −5%; cure development speed +10%." },
            { "ethics_watchdog", "More starting authority but no Bypass Safety Measures: starting authority +15; Bypass Safety Measures is permanently unavailable." },
            { "chaos_engineer", "Cheaper projects: all initiative project costs −10%." },
            { "medical_coordinator", "Less authority lost from deaths: authority loss from deaths −25%." },
            { "disaster_manager", "More resource bubbles: 1 extra clickable resource bubble every 4 days." },
            { "procurement_director", "Less authority lost from infection/panic: authority loss from infection/panic −25%." },
            { "checkpoint_enforcer", "Border Army: quarantine measures never end automatically." },
            { "quarantine_coordinator", "Preparedness: when a neighbouring country is infected, the local government applies quarantine on its own and gives its neighbours one round of economic aid (Non-Compliance −10%)." },
            { "local_outbreak_analyst", "Self-Quarantine: when local infection exceeds 1/3, the local government locks down on its own." },
            { "national_outbreak_analyst", "Quarantine effectiveness +15%; Non-Compliance caused by quarantine −20%." },
            { "celebrity_scientist", "Less travel to infected areas: air and sea transmission from infected regions −20% each." },
            { "airport_controller", "Lower air travel transmission: air transmission −15%." },
            { "port_controller", "Lower sea travel transmission: sea transmission −15%." },
            { "land_border_controller", "Lower land transmission: land transmission −15%." },
            { "molecular_biologist", "Faster analysis and lower cure requirement: analysis speed +10%; cure requirement −10%." },
            { "forensic_epidemiologist", "Faster cure research and stronger response: cure development speed +10%; response project effectiveness +10%." }
        };

        public static bool IsReworkGene(string id)
        {
            return id != null && Names.ContainsKey(id);
        }
    }
}
