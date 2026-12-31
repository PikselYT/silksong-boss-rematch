using System.Linq;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace PikselytMod
{
    /// <summary>
    /// Skąd wiadomo, że walka się zaczęła i skończyła: z tego, co sama arena o sobie wie.
    /// Zdrowie bossa się do tego nie nadaje, bo część bossów między fazami spada do zera i wstaje.
    /// </summary>
    internal abstract class Arena
    {
        public abstract bool Started { get; }
        public abstract bool Won { get; }

        /// <summary>Null, dopóki arena się nie wczytała.</summary>
        public static Arena Find(Boss boss) => boss.Control == null ? (Arena)Waves.Find(boss) : Automat.Find(boss);

        /// <summary>Zamykana arena z falami przeciwników, wspólna dla wielu walk w grze.</summary>
        private class Waves : Arena
        {
            private static readonly FieldInfo started = AccessTools.Field(typeof(BattleScene), "started"), completed = AccessTools.Field(typeof(BattleScene), "completed");
            private BattleScene scene;

            public static Waves Find(Boss boss)
            {
                BattleScene s = Object.FindObjectsByType<BattleScene>(FindObjectsInactive.Include, FindObjectsSortMode.None).FirstOrDefault(x => x.setPDBoolOnEnd == boss.Defeated);
                return s ? new Waves { scene = s } : null;
            }

            public override bool Started => scene && ((bool)started.GetValue(scene) || Won);
            public override bool Won => scene && (bool)completed.GetValue(scene);
        }

        /// <summary>Arena sterowana własnym automatem PlayMaker.</summary>
        private class Automat : Arena
        {
            private PlayMakerFSM fsm;
            private Boss boss;

            public static Automat Find(Boss boss)
            {
                PlayMakerFSM f = Object.FindObjectsByType<PlayMakerFSM>(FindObjectsInactive.Include, FindObjectsSortMode.None).FirstOrDefault(x => x.name + "/" + x.FsmName == boss.Control);
                return f ? new Automat { fsm = f, boss = boss } : null;
            }

            private string State => fsm ? fsm.ActiveStateName : "";
            public override bool Started => !string.IsNullOrEmpty(State) && !boss.Idle.Contains(State);
            public override bool Won => boss.Over.Contains(State);
        }
    }
}
