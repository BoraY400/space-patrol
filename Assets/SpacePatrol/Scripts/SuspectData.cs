using System;
using System.Linq;

namespace SpacePatrol
{
    public enum RiskLevel { Low, Medium, High }

    [Serializable]
    public class SuspectData
    {
        static readonly string[] FemaleNames =
        {
            "Mira", "Ife", "Lena", "Yuki", "Priya", "Selin", "Anouk", "Zadie", "Elif", "Nadia", "Aylin", "Sana", "Ada", "Noor", "Greta"
        };

        public string fullName;
        public string idNumber;
        public string storyId;
        public string originId;
        public string jobId;
        public string alienSpecies;
        public bool female;
        public int castIndex;
        public RiskLevel risk;

        [NonSerialized] public Visitor Case;

        public bool IsAlien => !string.IsNullOrEmpty(alienSpecies);

        public static SuspectData Create(Visitor visitor, int level, int order)
        {
            var facts = Drama.Facts[visitor.Story];
            int strange = GameRules.ReportKeys(level).Count(k => visitor.Cond[k] != "ok" && !visitor.Jam.Contains(k));
            return new SuspectData
            {
                fullName = visitor.Name,
                idNumber = visitor.Id,
                storyId = visitor.Story,
                originId = facts[0],
                jobId = facts[2],
                alienSpecies = visitor.Alien,
                female = Array.IndexOf(FemaleNames, visitor.Name.Split(' ')[0]) >= 0,
                castIndex = order,
                risk = strange == 0 ? RiskLevel.Low : strange < 3 ? RiskLevel.Medium : RiskLevel.High,
                Case = visitor
            };
        }
    }
}
