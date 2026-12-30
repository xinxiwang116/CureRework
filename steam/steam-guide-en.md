Cure Mode Rework — 25 reworked advisors · 14 events · new mechanics (BepInEx)

Cure Mode Rework is a BepInEx mod for Plague Inc: Evolved that reworks Cure Mode: 25 brand-new advisors, 14 global events, a new resource, new rules and a couple of UI additions. English & Simplified Chinese, following the game language setting.

DOWNLOAD (GitHub Releases)
https://github.com/xinxiwang116/CureRework/releases/latest


WHAT IT CHANGES

• 25 advisors completely reworked — all 5 categories × 5 advisors get a new name, description and effect (same slots / unlock order / icons).
   Vanguard: +3 deployable field investigation teams (4 total) · Commander: Targeted Quarantine also quarantines the worst neighbouring country (free) · Logistics Department: daily resource income +20%, Targeted Economic Aid recovery +25% · WHO: global infection rate −5%, poor countries an extra −5% · AI Border Tracing: contact tracing +25%, air/sea/land screening +10% each · International Aid: International Aid Points cap +2, gain speed +50%, start with +1 point · Cost Cutting: all project costs −10% · Border Army: quarantine measures never end automatically · Safety Inspector: +15 starting authority, Bypass Safety Measures locked · Genetic Analyst: analysis speed +10%, cure requirement −10% … and 15 more.

• International Aid Points — new resource: +1 every 5 days (cap 5, start 0). Every 10 days from day 20 (when you have ≥1 point) an International Aid Event spends 1 point and grants a random free technology.

• International Aid Focus panel — on the left of the Response tab, a small panel lets you choose Quarantine / Operation / Response. International Aid Events then pick their free technology from that branch. Click again to reset to Any.

• 14 global events: International Aid, Overtime, AI Research, Online Games, Regional Climate, Long-Term Preparation (with a special China government version), HQ Pressure, Party Members, China Medical Supplies, Trial Drug, China Speed, Corrupt Officials, Debunk Rumors, Iron Fist.

• Extra rules: research success (entering the production stage) gives +15% authority and locks authority from then on; research success also starts distribution while production continues (production and distribution in parallel); when a country fully recovers → +3% authority; cured > infected → +20% research speed.

• All added text is in English and Simplified Chinese, following the game's language setting. Country names use the game's own localisation.


INSTALL — recommended: bundle (includes BepInEx 5.4.23.6 x64)
1. Close the game.
2. Download CureRework-v0.10.1-bundle.zip from the Releases page and extract ALL its files directly into the Plague Inc: Evolved folder — the one that contains PlagueIncEvolved.exe (usually ...\Steam\steamapps\common\PlagueInc\).
3. Start the game and open Cure Mode.
4. Verify: BepInEx\LogOutput.log should contain "CureRework 0.10.1 loading" and "Harmony PatchAll OK".

Already using BepInEx 5.4.x x64? Use the plugin-only zip: copy BepInEx\plugins\CureRework\CureRework.dll into your own BepInEx\plugins\CureRework\.

UNINSTALL
Delete BepInEx\plugins\CureRework\. To remove everything, delete BepInEx\, winhttp.dll, doorstop_config.ini, .doorstop_version and changelog.txt from the game folder.

NOTES
• Single-player; multiplayer is untested. Back up your saves first.
• Game updates can break BepInEx/Harmony patches — check the Releases page for an updated version.
• Source, changelog, screenshots: see the GitHub repository.
• Feedback / bug reports: leave a comment here or open a GitHub issue.
