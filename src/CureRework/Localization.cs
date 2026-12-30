using System;

namespace CureRework
{
    /// <summary>跟随游戏语言设置（CLocalisationManager.ActiveLanguage）：中文用原文，其他语言用英文。</summary>
    internal static class Loc
    {
        public static bool IsChinese()
        {
            try
            {
                string lang = CLocalisationManager.ActiveLanguage;
                if (string.IsNullOrEmpty(lang)) return true;
                return lang.IndexOf("Chinese", StringComparison.OrdinalIgnoreCase) >= 0;
            }
            catch { return true; }
        }

        public static string CountryName(Country c)
        {
            if (c == null) return "";
            try
            {
                string t = CLocalisationManager.GetText(c.name);
                if (!string.IsNullOrEmpty(t)) return t;
            }
            catch { }
            return c.name;
        }

        public static string T(string zh, string en)
        {
            return IsChinese() ? zh : en;
        }
    }
}
