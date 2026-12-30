# Changelog

All notable changes to CureRework. Latest: **v0.10.1**.

## v0.10.1 — 2026-12-29

- Localize country names in all event messages via the game's own localisation (`CLocalisationManager.GetText(country.name)`), so Chinese shows 英国 / 中非地区 instead of UK / Central Africa. Localised list separators.
- 中文下事件弹窗里的国家名改用游戏本地化（UK → 英国 等），并本地化顿号/逗号分隔符。

## v0.10.0 — 2026-12-29

- **Language alignment**: every mod string now follows the game language setting. Added English advisor names/descriptions, English event popups/news, English HUD and focus panel text. Simplified Chinese stays as before; other languages fall back to English. The authority-freeze tooltip text now covers zh-Hans / zh-Hant / English.
- 全部 mod 文案跟随游戏语言设置：新增顾问英文名/描述、事件英文文案、HUD 与面板英文；简体中文保持原文，其他语言英文兜底。

## v0.9.0 — 2026-12-28

- **Authority lock moved earlier**: it now starts when research succeeds (Development → Manufacture) instead of after manufacturing completes.
- **Produce and distribute in parallel**: research success starts cure distribution immediately; when manufacturing completes, distribution is complete.
- 威望锁定从「生产完成」提前到「研发成功（进入生产阶段）」；研发成功即开始边生产边分发，生产完即分发完。

## v0.8.2 — 2026-12-28

- Fix: the International Aid focus panel on the Response tab did not show (the cure-mode disease screen is `OutbreakScreen_Cure`; visibility is now detected via `CUIManager.GetCurrentScreen()` + `currentSubscreen`).
- 修复：反应页的「国际援助侧重方向」面板不显示（解药模式当前屏幕为 `OutbreakScreen_Cure`）。

## v0.8.0 — 2026-12-28

- New **International Aid → Focus** panel on the Response tab (Quarantine / Operation / Response): restricts the free technology from International Aid Events to the chosen branch. HUD shows the focus.
- 反应页新增「国际援助侧重方向」面板：隔离 / 行动 / 反应 三个按钮，决定国际援助事件从哪个分支抽免费科技。

## v0.7.0 — 2026-12-28

- Second batch of common events: **Trial Drug**, **China Speed**, **Corrupt Officials**, **Debunk Rumors**, **Iron Fist**.
- 第二批通用事件：试用药、中国速度、处决贪官、辟谣、铁拳出击。

## v0.6.0 — 2026-12-27

- First batch of common events: **Long-Term Preparation** (with China government variant), **HQ Pressure**, **Party Members**, **China Medical Supplies**.
- 第一批通用事件：长期准备（中国版政府文案+额外效果）、总部施压、党员协助、中国医疗物资。

## v0.5.0 — 2026-12-23

- Fix: the chosen advisor team is shown again on the Control tab (restored `disease.genes.Add(gene)` that the ApplyGene prefix skipped).
- 修复：控制界面不显示所选的顾问团队（补回被 prefix 跳过的 `genes.Add(gene)`）。

## v0.4.0 — 2026-12-23

- Fix: with 权威媒体 (Authoritative Media) selected, the Censorship / Fake News descriptions now say 2 months instead of 1 month (both languages).
- 修复：权威媒体下「信息审查」「假新闻」说明文字由 1 个月改为 2 个月。

## v0.3.0 — 2026-12-23

- Fix: with 先锋队 (Vanguard), the 3 extra investigation teams could not move. Added multi-team scheduling (rotate idle teams, restore hasTeam).
- 修复：先锋队 +3 调查队中另外三支不能动 —— 新增多队轮换调度补丁。

## v0.2.0 — 2026-12-22

- First release: 25 reworked advisors, 5 events, 4 bonus rules, International Aid Points.
- 首版：25 个顾问重做、5 个事件、4 条补充规则、国际援助点。
