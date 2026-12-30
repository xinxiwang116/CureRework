# 发布指南：GitHub + Steam 社区（中文）

这个文件夹里的东西都是给 GitHub 仓库 / Steam 发帖准备的，直接照下面做就行。

> **状态（2026-12-30）：已全部发布。** GitHub 仓库：https://github.com/xinxiwang116/CureRework （Release v0.10.1 已上传）；Steam 中文指南：https://steamcommunity.com/sharedfiles/filedetails/?id=3866391486 ；英文指南：https://steamcommunity.com/sharedfiles/filedetails/?id=3866420507 ；中文讨论帖：https://steamcommunity.com/app/246620/discussions/0/694282118369383814/ ；英文讨论帖：https://steamcommunity.com/app/246620/discussions/0/694282118369383702/ 。下面的步骤留作以后更新版本时参考。

## 文件夹里有什么

- `README.md` / `README.zh-CN.md` —— GitHub 仓库首页（英 / 中）
- `CHANGELOG.md` / `RELEASE_NOTES_v0.10.1.md` —— 更新日志 / Release 说明
- `src/CureRework/` —— 源码（csproj 已改成可移植：`dotnet build -c Release -p:GameDir="游戏目录"`）
- `docs/` / `screenshots/` —— 设计文档 + 4 张截图
- `releases/CureRework-v0.10.1-bundle.zip` —— 完整包（含 BepInEx 5.4.23.6 x64，推荐）
- `releases/CureRework-v0.10.1-plugin-only.zip` —— 只有 dll（已经装过 BepInEx 的用）
- `releases/INSTALL.txt` —— 已打进 zip 的安装说明
- `steam/steam-guide-en.md` / `steam-guide-zh.md` —— Steam 社区指南正文（英文 / 中文）
- `steam/steam-discussion-en.md` / `steam-discussion-zh.md` —— Steam 讨论区帖子（英文 / 中文）

---

## 第一步：GitHub 仓库

1. 打开 https://github.com/new → Repository name 填 `CureRework` → 选 Public → 不要勾 README（我们自带）→ Create repository。
2. 在空仓库页面点 **uploading an existing file**（或访问 https://github.com/<你的用户名>/CureRework/upload/main）。
3. 把 `CureRework-Publish` 文件夹里的**所有文件和文件夹**拖进上传框（README.md、README.zh-CN.md、CHANGELOG.md、RELEASE_NOTES_v0.10.1.md、src、docs、screenshots、releases、steam、PUBLISH_STEPS.md 全部拖进去；`releases/` 里的两个 zip 也一起）。
4. 等上传完 → Commit changes。
5. 打开仓库 **Releases** → **Draft a new release**：
   - Choose a tag → 新建 tag：`v0.10.1`
   - Release title：`CureRework v0.10.1`
   - 正文：把 `RELEASE_NOTES_v0.10.1.md` 内容粘进去
   - 下方 **Attach binaries** 上传两个 zip：`releases/CureRework-v0.10.1-bundle.zip`、`releases/CureRework-v0.10.1-plugin-only.zip`
   - Publish release
6. 你的下载链接就是：`https://github.com/<你的用户名>/CureRework/releases/latest`
   （也可以顺手在仓库 About 里加 description：`Cure Mode rework mod for Plague Inc: Evolved — 25 advisors, 14 events, new mechanics. BepInEx.`）

## 第二步：把占位符换成你的 GitHub 链接

`steam/` 里 4 个文件都有 `https://github.com/YOUR_GITHUB_USERNAME/CureRework/releases/latest`。把 `YOUR_GITHUB_USERNAME` 换成你的 GitHub 用户名即可。
（别忘了 `README.md` 里也确认一下 Releases 链接是相对的 `/releases/latest`，应该没问题。）

## 第三步：Steam 社区指南

1. Steam → 库 → 右键 Plague Inc: Evolved → 社区中心 → **指南（Guides）** → **创建指南**（网页：https://steamcommunity.com/app/246620/guides/ → Create a Guide）。
2. **英文指南**：Language 选 **English**；Title 用 `steam-guide-en.md` 的第一行；正文粘贴第一行之后的全部内容。
3. **中文指南**：再创建一篇，Language 选 **简体中文**；Title 用 `steam-guide-zh.md` 第一行；正文同样的粘法。
4. 两篇里都用编辑器的「插入图片」上传 `screenshots/` 里的 4 张图（可以放在开头或对应位置）——Steam 的图需要你自己在编辑器里上传，链接才会生效。
5. 发布后，可以在指南里补一句“下载见 GitHub Releases”。

## 第四步：Steam 讨论区

1. 社区中心 → **讨论（Discussions）** → New Topic → 选 General Discussions。
2. 英文帖：Title 用 `steam-discussion-en.md` 的 `TITLE:` 行（不带	`TITLE:` 前缀），正文用其余内容。
3. 中文帖：同样用 `steam-discussion-zh.md`，发到中文讨论区（没有的话就在主区标题带 [中文] 发）。
4. 也可以把帖子链接补到指南评论区，或反过来。

## 提示

- 版本号现在是 **v0.10.1**；以后更新记得改 README/CHANGELOG、打新 tag、重新上传 zip。
- 可以给仓库加 topics：`plague-inc`, `plague-inc-evolved`, `bepinex`, `mod`, `cure-mode`。
- 如果不想公开源码，可以把 `src/` 拿掉再传（不过源码也是卖点）。
- 许可（License）文件我还没放；想用 MIT 之类的可以在 GitHub 加 LICENSE，或告诉我来写。
