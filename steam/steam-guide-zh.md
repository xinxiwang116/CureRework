解药模式大改版 CureRework — 25 个新顾问 · 14 个事件 · 新机制（BepInEx 插件）

《瘟疫公司：进化》解药模式的 BepInEx 模组：25 个顾问全部重做、14 个全局事件、新资源「国际援助点」、新规则，外加几个界面小改动。中英双语，跟随游戏语言设置。

下载地址（GitHub Releases）
https://github.com/xinxiwang116/CureRework/releases/latest


改动内容

• 25 个顾问全部重做（5 类 × 5）：槽位、解锁顺序、图标不变，名字/描述/效果全换。
   先锋队：可部署的实地调查员小队 +3（共 4 支）· 总指挥：定向隔离额外带上感染最重的相邻 1 国 · 后勤部门：每日资源 +20%，定向经济援助恢复 +25% · 世卫组织：全球感染率 −5%，贫困地区再 −5% · AI 边境审查追踪：接触追踪 +25%，空/海/陆筛查各 +10% · 国际援助：国际援助点上限 +2，获得速度 +50%，开局 +1 点 · 节流：所有项目成本 −10% · 边境军队：隔离不会自动解除 · 安全监察员：开局威望 +15，封锁「绕过安全检查」 · 基因分析师：分析速度 +10%，解药需求 −10% …… 还有 15 个。

• 国际援助点 —— 新资源：每 5 天 +1（上限 5，开局 0）。第 20 天起每 10 天，若 ≥1 点则触发「国际援助事件」：消耗 1 点，随机送一个免费科技。

• 国际援助「侧重方向」面板 —— 在科技树「反应」页左侧：选 隔离 / 行动 / 反应，之后的国际援助事件就只从该分支抽免费科技（再点一次回到「不限」）。

• 14 个全局事件：国际援助、加班、AI 参与研发、网络游戏数量增加、地区气候变化、长期准备（中国为政府版）、总部施压、党员协助、中国医疗物资、试用药、中国速度、处决贪官、辟谣、铁拳出击。

• 补充规则：解药研发成功（进入生产阶段）→ 威望 +15% 并且从此锁住威望（不再下降）；研发成功即开始分发（边生产边分发）；某国全愈 → 威望 +3%；治愈人数 > 感染人数 → 解药研发速度 +20%。

• 全部新增文字都有中文 / English 两套，跟随游戏语言设置；国家名使用游戏自带本地化（UK → 英国）。


安装 —— 推荐用完整包（含 BepInEx 5.4.23.6 x64）
1. 关闭游戏。
2. 到 Releases 下载 CureRework-v0.10.1-bundle.zip，把里面全部文件直接解压到游戏目录（有 PlagueIncEvolved.exe 的文件夹，通常是 ...\Steam\steamapps\common\PlagueInc\）。
3. 启动游戏，进入解药模式。
4. 验证：BepInEx\LogOutput.log 里应有 "CureRework 0.10.1 loading" 和 "Harmony PatchAll OK"。

已经装过 BepInEx 5.4.x x64：用 plugin-only zip，只把 BepInEx\plugins\CureRework\CureRework.dll 复制到自己的 BepInEx\plugins\CureRework\ 里。

卸载
删 BepInEx\plugins\CureRework\ 即可。要全部还原，删游戏目录的 BepInEx\、winhttp.dll、doorstop_config.ini、.doorstop_version、changelog.txt。

注意
• 仅单人；多人未测试。先备份存档。
• 游戏更新可能导致 BepInEx/Harmony 补丁失效，去 Releases 看有没有新版。
• 源码、更新日志、截图：见 GitHub 仓库。
• 问题反馈：在本指南留言，或在 GitHub 开 issue。
