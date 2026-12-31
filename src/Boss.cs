using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace PikselytMod
{
    /// <summary>Jedna walka do powtórzenia: gdzie jest arena i co gra musi „zapomnieć", żeby boss znów tam stał.</summary>
    internal class Boss
    {
        /// <summary>Nazwa wpisu w dzienniku łowcy, z niego bierze się imię w języku gry.</summary>
        public string Journal, Scene, Gate;
        /// <summary>Przełącznik, który gra ustawia po wygranej. Po nim widać, że gracz już tego bossa pokonał.</summary>
        public string Defeated;
        /// <summary>Przełączniki „już spotkany": ustawione skracają wejście bossa.</summary>
        public string[] Encountered = new string[0];
        /// <summary>Przełączniki świata, które chowają bossa, np. wydarzenia trzeciego aktu.</summary>
        public string[] Hiding = new string[0];
        /// <summary>Obiekty bossa, których dotyczy skalowanie.</summary>
        public string[] Enemies;
        /// <summary>Automat areny „obiekt/nazwa", jego stany przed walką i po wygranej. Null, gdy arena to zwykły BattleScene.</summary>
        public string Control;
        public string[] Idle, Over;
        /// <summary>Sceny, których zapamiętany stan trzeba wyczyścić.</summary>
        public string[] Rooms;
        /// <summary>Końcowych bossów nie skalujemy.</summary>
        public bool Final;

        public static readonly Boss[] All =
        {
            // Arena sterowana jednym automatem.
            new Boss { Journal = "Splinter Queen", Scene = "Shellwood_18", Gate = "left1", Defeated = "defeatedSplinterQueen",
                Encountered = new[] { "encounteredSplinterQueen" }, Enemies = new[] { "Splinter Queen" },
                Control = "Boss Scene/Battle Control", Idle = new[] { "Pause", "Init", "Idle", "Start Tension" }, Over = new[] { "Defeat Pause", "End" }, Rooms = new[] { "Shellwood_18" } },
            // Zamknięta arena z falami (BattleScene).
            new Boss { Journal = "Slab Fly Broodmother", Scene = "Slab_16b", Gate = "left1", Defeated = "defeatedBroodMother",
                Enemies = new[] { "Slab Fly Broodmother" }, Rooms = new[] { "Slab_16b" } },
            // Dwóch przeciwników w osobno dogrywanej scenie.
            new Boss { Journal = "Clockwork Dancer", Scene = "Cog_Dancers", Gate = "right1", Defeated = "defeatedCogworkDancers",
                Encountered = new[] { "encounteredCogworkDancers" }, Hiding = new[] { "blackThreadWorld" }, Enemies = new[] { "Dancer A", "Dancer B" },
                Control = "Dancer Control/Control", Idle = new[] { "Init", "Deactivate Positions", "Encountered?", "Dormant" }, Over = new[] { "Final Kill", "End" }, Rooms = new[] { "Cog_Dancers", "Cog_Dancers_boss" } }
        };

        public static IEnumerable<Boss> Beaten() => All.Where(b => b.IsDefeated);

        public string Name
        {
            get
            {
                EnemyJournalRecord record = EnemyJournalManager.GetRecord(Journal);
                return record ? record.DisplayName.ToString() : Journal;
            }
        }

        public bool IsDefeated
        {
            get => (bool)Field(Defeated).GetValue(PlayerData.instance);
        }

        /// <summary>Działa tylko w pamięci. Wołać dopiero, gdy zapis jest zablokowany, a stan sprzed walki odłożony.</summary>
        public void Forget()
        {
            Field(Defeated).SetValue(PlayerData.instance, false);
            foreach (string h in Hiding) Field(h).SetValue(PlayerData.instance, false);
            foreach (string e in Encountered) Field(e).SetValue(PlayerData.instance, true);
            SceneData.instance.PersistentBools.Mutate(d =>
            {
                if (Rooms.Any(r => string.Equals(r, d.SceneName, StringComparison.OrdinalIgnoreCase)) && d.ID.StartsWith("Battle", StringComparison.OrdinalIgnoreCase)) d.Value = false;
            });
        }

        private static FieldInfo Field(string name) =>
            typeof(PlayerData).GetField(name) ?? throw new MissingFieldException("PlayerData." + name);
    }
}
