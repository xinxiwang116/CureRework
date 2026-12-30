using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace CureRework
{
    [BepInPlugin("com.cure.reshuffle", "Cure Mode Rework", "0.10.1")]
    public class Plugin : BaseUnityPlugin
    {
        internal static ManualLogSource Log;
        private GUIStyle _aidStyle;
        private GUIStyle _panelTitleStyle;
        private GUIStyle _panelLabelStyle;
        private GUIStyle _panelBtnStyle;
        private GUIStyle _panelBtnOnStyle;
        private Texture2D _panelBg;
        private Texture2D _btnBg;
        private Texture2D _btnOnBg;
        private static System.Reflection.FieldInfo _subscreenField;
        private float _lastDiag;
        private float _lastErrLog;
        private float _lastPanelLog;

        private void Awake()
        {
            Log = Logger;
            Log.LogInfo("CureRework 0.10.1 loading (25 advisors + 5 events + 9 common events + aid focus UI + research-lock + localization)...");
            try
            {
                Harmony harmony = new Harmony("com.cure.reshuffle");
                harmony.PatchAll();
                Log.LogInfo("Harmony PatchAll OK");
            }
            catch (System.Exception ex)
            {
                Log.LogError("Harmony PatchAll failed: " + ex);
            }
        }

        private static string FocusLabel(string focus)
        {
            if (focus == "transmission") return Loc.T("隔离", "Quarantine");
            if (focus == "ability") return Loc.T("行动", "Operation");
            if (focus == "symptom") return Loc.T("反应", "Response");
            return Loc.T("不限", "Any");
        }

        private void OnGUI()
        {
            try
            {
                bool hasPlayer = CGameManager.localPlayerInfo != null && CGameManager.localPlayerInfo.disease != null;
                Disease disease = hasPlayer ? CGameManager.localPlayerInfo.disease : null;
                bool isCure = disease != null && disease.isCure;
                CureState st = isCure ? CureStates.TryGet(disease) : null;
                bool applied = st != null && st.CureGenesApplied;

                if (CDiseaseScreen.instance != null && Time.realtimeSinceStartup - _lastDiag > 1f)
                {
                    _lastDiag = Time.realtimeSinceStartup;
                    try
                    {
                        string curName = "null";
                        string curType = "null";
                        int curSub = -1;
                        if (CUIManager.instance != null)
                        {
                            IGameScreen cur = CUIManager.instance.GetCurrentScreen();
                            if (cur != null) { curName = cur.name; curType = cur.GetType().FullName; curSub = GetSubscreenOf(cur); }
                        }
                        Log.LogInfo("[UI] sub=" + CurrentDiseaseSubscreen() + " cur=" + curName + " curType=" + curType + " curSub=" + curSub + " active=" + CDiseaseScreen.instance.gameObject.activeInHierarchy
                            + " hasPlayer=" + hasPlayer + " isCure=" + isCure + " stNull=" + (st == null) + " applied=" + applied);
                    }
                    catch (System.Exception dg) { Log.LogInfo("[UI] diag error: " + dg.Message); }
                }

                if (!hasPlayer) return;
                if (!isCure) return;
                if (st == null || !st.CureGenesApplied) return;
                if (_aidStyle == null)
                {
                    _aidStyle = new GUIStyle(GUI.skin.label);
                    _aidStyle.fontSize = 16;
                    _aidStyle.fontStyle = FontStyle.Bold;
                }
                string aidText = Loc.T("国际援助点: ", "International Aid Points: ") + st.AidPoints;
                if (!string.IsNullOrEmpty(st.AidFocus)) aidText += Loc.T("   侧重: ", "   Focus: ") + FocusLabel(st.AidFocus);
                GUI.Label(new Rect(16f, 16f, 500f, 30f), aidText, _aidStyle);

                DrawAidFocusPanel(st);
            }
            catch (System.Exception ex)
            {
                if (Time.realtimeSinceStartup - _lastErrLog > 2f)
                {
                    _lastErrLog = Time.realtimeSinceStartup;
                    Log.LogError("OnGUI error: " + ex);
                }
            }
        }

        private void DrawAidFocusPanel(CureState st)
        {
            try
            {
                if (CUIManager.instance == null) return;
                IGameScreen curScreen = CUIManager.instance.GetCurrentScreen();
                if (curScreen == null) return;
                if (curScreen.name == null || !curScreen.name.StartsWith("OutbreakScreen_Cure")) return;
                if (!curScreen.gameObject.activeInHierarchy) return;
                int curSub = GetSubscreenOf(curScreen);
                if (curSub != 2) return; // 2 = 反应页
                if (Time.realtimeSinceStartup - _lastPanelLog > 3f)
                {
                    _lastPanelLog = Time.realtimeSinceStartup;
                    Log.LogInfo("[UI] panel drawn. Screen=" + Screen.width + "x" + Screen.height + " sub=" + curSub + " type=" + curScreen.GetType().Name);
                }

                if (_panelBg == null) BuildPanelStyles();

                float w = Screen.width;
                float h = Screen.height;
                float px = w * 0.036f;
                float py = h * 0.245f;
                float pw = w * 0.083f;

                GUI.DrawTexture(new Rect(px, py, pw, h * 0.30f), _panelBg, ScaleMode.StretchToFill);
                GUI.Label(new Rect(px + 8f, py + 4f, pw - 16f, 26f), Loc.T("国际援助", "International Aid"), _panelTitleStyle);
                GUI.Label(new Rect(px + 8f, py + 28f, pw - 16f, 20f), Loc.T("侧重方向", "Focus"), _panelLabelStyle);

                string[] labels = { Loc.T("隔离", "Quarantine"), Loc.T("行动", "Operation"), Loc.T("反应", "Response") };
                string[] values = { "transmission", "ability", "symptom" };
                float by = py + 52f;
                for (int i = 0; i < 3; i++)
                {
                    bool on = st.AidFocus == values[i];
                    if (GUI.Button(new Rect(px + 10f, by, pw - 20f, 34f), (on ? "● " : "") + labels[i], on ? _panelBtnOnStyle : _panelBtnStyle))
                    {
                        st.AidFocus = on ? "" : values[i];
                        Plugin.Log.LogInfo("国际援助侧重方向: " + FocusLabel(st.AidFocus));
                    }
                    by += 40f;
                }
                GUI.Label(new Rect(px + 8f, by + 4f, pw - 16f, 40f), Loc.T("当前: ", "Current: ") + FocusLabel(st.AidFocus), _panelLabelStyle);
            }
            catch { }
        }

        private static int GetSubscreenOf(object screen)
        {
            try
            {
                if (screen == null) return -1;
                System.Type t = screen.GetType();
                while (t != null)
                {
                    System.Reflection.FieldInfo f = t.GetField("currentSubscreen",
                        System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public);
                    if (f != null && f.FieldType == typeof(int)) return (int)f.GetValue(screen);
                    t = t.BaseType;
                }
                return -1;
            }
            catch { return -1; }
        }

        private static int CurrentDiseaseSubscreen()
        {
            try
            {
                if (CDiseaseScreen.instance == null) return -1;
                if (_subscreenField == null)
                {
                    _subscreenField = typeof(CDiseaseScreen).GetField("currentSubscreen",
                        System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
                }
                if (_subscreenField == null) return -1;
                return (int)_subscreenField.GetValue(CDiseaseScreen.instance);
            }
            catch { return -1; }
        }

        private void BuildPanelStyles()
        {
            _panelBg = new Texture2D(1, 1);
            _panelBg.SetPixel(0, 0, new Color(0.02f, 0.08f, 0.13f, 0.86f));
            _panelBg.Apply();
            _btnBg = new Texture2D(1, 1);
            _btnBg.SetPixel(0, 0, new Color(0.07f, 0.28f, 0.42f, 0.95f));
            _btnBg.Apply();
            _btnOnBg = new Texture2D(1, 1);
            _btnOnBg.SetPixel(0, 0, new Color(0.20f, 0.66f, 0.86f, 1f));
            _btnOnBg.Apply();

            _panelTitleStyle = new GUIStyle(GUI.skin.label);
            _panelTitleStyle.fontSize = 20;
            _panelTitleStyle.fontStyle = FontStyle.Bold;
            _panelTitleStyle.alignment = TextAnchor.MiddleLeft;
            _panelTitleStyle.normal.textColor = new Color(0.45f, 0.90f, 1f, 1f);

            _panelLabelStyle = new GUIStyle(GUI.skin.label);
            _panelLabelStyle.fontSize = 15;
            _panelLabelStyle.alignment = TextAnchor.MiddleLeft;
            _panelLabelStyle.normal.textColor = new Color(0.85f, 0.95f, 1f, 1f);

            _panelBtnStyle = new GUIStyle(GUI.skin.button);
            _panelBtnStyle.fontSize = 18;
            _panelBtnStyle.alignment = TextAnchor.MiddleCenter;
            _panelBtnStyle.normal.background = _btnBg;
            _panelBtnStyle.hover.background = _btnBg;
            _panelBtnStyle.active.background = _btnOnBg;
            _panelBtnStyle.normal.textColor = Color.white;
            _panelBtnStyle.hover.textColor = Color.white;
            _panelBtnStyle.active.textColor = Color.white;
            _panelBtnStyle.border = new RectOffset(0, 0, 0, 0);
            _panelBtnStyle.padding = new RectOffset(0, 0, 0, 0);

            _panelBtnOnStyle = new GUIStyle(_panelBtnStyle);
            _panelBtnOnStyle.normal.background = _btnOnBg;
            _panelBtnOnStyle.hover.background = _btnOnBg;
            _panelBtnOnStyle.normal.textColor = new Color(0.02f, 0.08f, 0.13f, 1f);
            _panelBtnOnStyle.hover.textColor = new Color(0.02f, 0.08f, 0.13f, 1f);
        }
    }
}
