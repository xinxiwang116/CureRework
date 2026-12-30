# CureRework — 《瘟疫公司：进化》解药模式大改版

一个 BepInEx 插件，把**解药模式**整体重做：25 个全新顾问、14 个全局事件、新资源「国际援助点」、新规则，以及几个小 UI 改动。**中文 / English** 跟随游戏语言设置。

> 瘟疫公司：进化 · PC（Steam）· BepInEx 5.4.x x64 · 单人

## 下载

- **推荐（第一次装）**：[CureRework-v0.10.1-bundle.zip](releases/CureRework-v0.10.1-bundle.zip) —— 含 BepInEx 5.4.23.6 x64 + 插件。
- **已经装过 BepInEx**：[CureRework-v0.10.1-plugin-only.zip](releases/CureRework-v0.10.1-plugin-only.zip) —— 只有 `BepInEx/plugins/CureRework/CureRework.dll`。
- 或去 [Releases 页面](../../releases/latest) 下载最新版。

English README: [README.md](README.md)

## Steam 社区

- Steam 指南（简体中文）：https://steamcommunity.com/sharedfiles/filedetails/?id=3866391486
- Steam 指南（English）：https://steamcommunity.com/sharedfiles/filedetails/?id=3866420507
- Steam 讨论帖（中文）：https://steamcommunity.com/app/246620/discussions/0/694282118369383814/
- Steam 讨论帖（English）：https://steamcommunity.com/app/246620/discussions/0/694282118369383702/

---

## 改动内容

### 25 个顾问重做（5 类 × 5 个）

原版 5 类 × 5 个顾问全部替换：槽位、解锁顺序、图标不变，名字和效果全部重写。部分亮点：

- **先锋队** —— 可部署的实地调查员小队 +3（共 4 支）
- **总指挥** —— 「定向隔离」额外把感染最重的相邻 1 国也纳入（不额外消耗）
- **后勤部门** —— 每日资源收入 +20%；「定向经济援助」的逆反恢复 +25%
- **世卫组织** —— 全球感染率 −5%，贫困地区再 −5%
- **AI 边境审查追踪** —— 接触追踪 +25%，空/海/陆入境筛查各 +10%
- **国际援助** —— 新资源「国际援助点」：上限 +2、获得速度 +50%、开局 +1
- **节流** —— 所有项目成本 −10%
- **边境军队** —— 隔离措施不会自动解除
- **安全监察员** —— 开局威望 +15；「绕过安全检查」永久不可用
- **基因分析师** —— 分析速度 +10%；解药需求 −10%
- ……其余 15 个见游戏内顾问界面。

### 国际援助点 与 国际援助事件

- 新资源：**国际援助点**。基础每 5 天 +1（上限 5，开局 0）。
- 第 20 天起，每 10 天检查一次：如果 ≥1 点且不在发放阶段，触发**国际援助事件**，消耗 1 点，随机送一个免费科技。
- 科技树**反应**页左侧有个小面板「国际援助 → 侧重方向」：选**隔离 / 行动 / 反应**，之后的国际援助事件就只从这个分支抽免费科技（再点一次回到「不限」）。

### 14 个全局事件

| 事件 | 触发 | 效果 |
|---|---|---|
| 加班 | 研发阶段，每 20 天 25% | 7 天内解药研发速度 +15% |
| AI 参与研发 | 研发阶段，每 25 天 20% | 7 天内解药研发速度 +20% |
| 网络游戏数量增加 | 每 15 天 25%（需有封锁） | 全体依从度 +10%，10 天封锁逆反增长 −20% |
| 地区气候变化 | 每 20 天 30% | 随机感染国 10 天感染率 ±20% |
| 长期准备 | 第 15 天起每 20 天 25% | 感染国：依从度 +10%、10 天逆反增长 −30%；中国版：依从度 +20%、10 天本地感染率 −10% |
| 总部施压 | 第 20 天起每 25 天 25% | 2 个非总部国：依从度 +15%、10 天逆反增长 −20% |
| 党员协助 | 第 20 天起每 25 天 20% | 全体：依从度 +5%、10 天逆反增长 −15% |
| 中国医疗物资 | 第 15 天起每 20 天 30% | 感染率最高 3 国：10 天当地病死率 −20% |
| 试用药 | 第 15 天起每 25 天 30% | 感染率最高 2 国：10 天当地感染率 −20% |
| 中国速度 | 第 20 天起每 30 天 20% | 15 天内国际援助事件间隔 10 → 5 天 |
| 处决贪官 | 第 15 天起每 25 天 20% | 资源 +5，威望 +5% |
| 辟谣 | 第 15 天起每 20 天 25% | 全体：依从度 +10%、10 天逆反增长 −20% |
| 铁拳出击 | 第 20 天起每 25 天 20% | 威望 +8%；全体依从度 +10% |
| 国际援助事件 | 见上 | 消耗 1 点国际援助点，随机送一个免费科技 |

### 补充规则

- 解药**研发成功**（研发 → 生产阶段）时：**威望 +15%**，并且**从此锁住威望**（不再下降）；原来要到生产完成才锁。
- 研发成功就**开始分发**——边生产边分发；生产完成即分发完成。
- 某国全愈（感染首次清零）：威望 +3%。
- 治愈人数 > 感染人数：解药研发速度 +20%。

### 界面 / 语言

- 反应页的**国际援助侧重方向**面板。
- 左上角 HUD 显示**国际援助点**。
- 所有新增名字、描述、弹窗、新闻、UI 文字都有**中文 / English**两套，跟随游戏的语言设置（其他语言先用英文兜底）。
- 国家名会用游戏自带本地化（如 UK → 英国）。

## 安装

### 完整包（含 BepInEx 5.4.23.6 x64）

1. 关闭游戏。
2. 把 `CureRework-v0.10.1-bundle.zip` 里的**全部内容**直接解压到游戏目录（有 `PlagueIncEvolved.exe` 的文件夹，一般是 `...\Steam\steamapps\common\PlagueInc\`）。
   - 解压后 `PlagueIncEvolved.exe` 旁边应该有 `BepInEx\core\...`、`winhttp.dll`、`doorstop_config.ini`、`.doorstop_version`、`changelog.txt`，以及 `BepInEx\plugins\CureRework\CureRework.dll`。
3. 启动游戏 → 进**解药模式**。
4. 验证：看 `BepInEx\LogOutput.log`，应该出现：

```
[Info   :Cure Mode Rework] CureRework 0.10.1 loading ...
[Info   :Cure Mode Rework] Harmony PatchAll OK
```

### 已经装过 BepInEx？

把 plugin-only zip 里的 `BepInEx/plugins/CureRework/CureRework.dll` 放到自己 `BepInEx\plugins\CureRework\` 就行（BepInEx 5.4.x x64）。

### 卸载

- 只删 mod：删 `BepInEx\plugins\CureRework\`。
- 全部还原：删游戏目录的 `BepInEx\`、`winhttp.dll`、`doorstop_config.ini`、`.doorstop_version`、`changelog.txt`。

## 注意 / 已知限制

- 仅单人；多人模式未测试。
- 游戏更新可能导致 Harmony 补丁失效——等新版或重装。
- 本 mod 是用 BepInEx 在运行时改游戏代码，不改任何原版文件。
- 事件计时、国际援助点、侧重方向等状态只在当前这局内存里，不写入存档。

## 截图

见 [screenshots/](screenshots/)。

## 从源码构建

需要 .NET SDK 8 + 装了 BepInEx 5.4.x 的 Plague Inc: Evolved。

```
cd src/CureRework
dotnet build -c Release -p:GameDir="D:\SteamLibrary\steamapps\common\PlagueInc"
```

默认 `GameDir` 是 `C:\Program Files (x86)\Steam\steamapps\common\PlagueInc`。

## 更新日志

见 [CHANGELOG.md](CHANGELOG.md)。最新 **v0.10.1**：语言对齐（中/英），国家名本地化。

## 致谢

- [BepInEx](https://github.com/BepInEx/BepInEx) / [Harmony](https://github.com/pardeike/Harmony)
- Plague Inc: Evolved © Ndemic Creations

非官方粉丝 mod，与 Ndemic Creations 无关。
