using System.Collections.Generic;

namespace CureRework
{
    internal sealed class CureState
    {
        public readonly HashSet<string> Genes = new HashSet<string>();

        public bool Has(string id) { return Genes.Contains(id); }

        public bool CureGenesApplied;
        public bool ExtraTeamsGranted;
        public bool NoticeApplied;
        public bool ProductionNoLoss;

        public int AidPoints;
        public string AidFocus = ""; // "", "transmission"=隔离, "ability"=行动, "symptom"=反应
        public int NextAidEventTurn = 20;
        public int NextOvertimeTurn = 15;
        public int NextAiTurn = 20;
        public int NextGamesTurn = 12;
        public int NextClimateTurn = 15;
        public int NextPrepareTurn = 15;
        public int NextPressureTurn = 20;
        public int NextPartyTurn = 20;
        public int NextMedicalSupplyTurn = 15;
        public int NextTrialDrugTurn = 15;
        public int NextChinaSpeedTurn = 20;
        public int NextExecuteCorruptTurn = 15;
        public int NextDebunkTurn = 15;
        public int NextIronFistTurn = 20;

        // 通用新事件窗口（到期清理见 TurnPatches.ExpireCountryWindow）
        public readonly Dictionary<Country, int> LongPreparedUntil = new Dictionary<Country, int>();
        public readonly Dictionary<Country, int> PreparedInfectivityUntil = new Dictionary<Country, int>();
        public readonly Dictionary<Country, int> PressuredUntil = new Dictionary<Country, int>();
        public readonly Dictionary<Country, int> MedicalSupplyUntil = new Dictionary<Country, int>();
        public int PartyUntil = -1;
        public readonly Dictionary<Country, int> TrialDrugUntil = new Dictionary<Country, int>();
        public int ChinaSpeedUntil = -1;
        public int DebunkUntil = -1;

        public int OvertimeUntil = -1;
        public int AiUntil = -1;
        public int LockdownUnrestUntil = -1;

        public readonly HashSet<Country> SelfLocked = new HashSet<Country>();
        public readonly HashSet<Country> RecoveredAwarded = new HashSet<Country>();
        public readonly HashSet<Country> NeighbourAided = new HashSet<Country>();
        public readonly Dictionary<Country, int> ClimateUntil = new Dictionary<Country, int>();
        public readonly Dictionary<Country, float> ClimateDelta = new Dictionary<Country, float>();

        public int LastTurn = -1;
    }

    internal static class CureStates
    {
        private static readonly Dictionary<Disease, CureState> Map = new Dictionary<Disease, CureState>();

        public static CureState Get(Disease disease)
        {
            CureState s;
            if (!Map.TryGetValue(disease, out s))
            {
                s = new CureState();
                Map[disease] = s;
            }
            return s;
        }

        public static CureState TryGet(Disease disease)
        {
            if (disease == null) return null;
            CureState s;
            return Map.TryGetValue(disease, out s) ? s : null;
        }
    }
}
