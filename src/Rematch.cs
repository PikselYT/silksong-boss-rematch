using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using GlobalEnums;
using HarmonyLib;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace PikselytMod
{
    internal enum Outcome { Won, Lost, Left }

    /// <summary>
    /// Przebieg jednej powtórki: ławka, arena, walka, ławka. Postęp gry jest odłożony na bok przed wyjściem
    /// i wraca w całości, niezależnie od tego, jak walka się skończy.
    /// </summary>
    internal class Rematch : MonoBehaviour
    {
        private const float AfterWin = 3f;

        private enum Stage { None, Going, Waiting, Fighting, Won, Returning }

        public static int HealthPercent = 100, DamageMultiplier = 1;

        public static Boss Current { get; private set; }
        public static float Seconds { get; private set; }
        public static int Hits { get; private set; }
        public static bool Running => stage != Stage.None;
        public static bool Clock => stage == Stage.Fighting || stage == Stage.Won;
        public static event Action<Boss, Outcome, float, int> Finished;

        private static Stage stage;
        private static Rematch instance;
        private static Snapshot before;
        private static bool ownTransition;
        private static readonly List<HealthManager> enemies = new List<HealthManager>();
        private static Arena arena;
        private static readonly Dictionary<HealthManager, float> owed = new Dictionary<HealthManager, float>();
        private float nextSearch, wonAt;

        public static void Install(Harmony harmony)
        {
            var go = new GameObject(ModInfo.Id + ".Rematch") { hideFlags = HideFlags.HideAndDontSave };
            DontDestroyOnLoad(go);
            instance = go.AddComponent<Rematch>();
            harmony.PatchAll(typeof(HeroDied));
            harmony.PatchAll(typeof(LeavingRoom));
            harmony.PatchAll(typeof(BossHurt));
            harmony.PatchAll(typeof(HeroHurt));
            harmony.PatchAll(typeof(HealthLost));
        }

        /// <summary>Null oznacza zgodę, inaczej powód odmowy.</summary>
        public static string WhyNot()
        {
            GameManager gm = GameManager.SilentInstance;
            HeroController hero = HeroController.SilentInstance;
            if (Running) return "walka już trwa";
            if (!gm || !hero || gm.playerData == null || !gm.IsGameplayScene()) return "poza rozgrywką";
            if (gm.GameState != GameState.PLAYING) return "stan gry " + gm.GameState;
            if (gm.IsInSceneTransition || !gm.HasFinishedEnteringScene) return "trwa przejście między lokacjami";
            if (!gm.playerData.atBench) return "Hornet nie siedzi na ławce";
            if (hero.cState.dead || GenericMessageCanvas.IsActive) return "gra jest teraz zajęta";
            return null;
        }

        public static bool TryStart(Boss boss)
        {
            string reason = WhyNot() ?? (boss.IsDefeated ? null : "boss nie był jeszcze pokonany");
            if (reason != null) { Log.Info("walka odrzucona: " + reason); return false; }
            Current = boss;
            Seconds = 0;
            Hits = 0;
            enemies.Clear();
            arena = null;
            owed.Clear();
            stage = Stage.Going;
            instance.StartCoroutine(instance.Go());
            return true;
        }

        private IEnumerator Go()
        {
            GameManager gm = GameManager.instance;
            bool? saved = null;
            gm.SaveGame(ok => saved = ok);
            while (!saved.HasValue) yield return null;
            if (!saved.Value) { Log.Error("gra nie zapisała postępu, walka odwołana"); stage = Stage.None; yield break; }

            try
            {
                before = Snapshot.Take();
                SaveGuard.Blocked = true;
                Current.Forget();
                PlayerData pd = gm.playerData;
                pd.permadeathMode = PermadeathModes.Off; // przegrana powtórka nie kończy gry w trybie stalowej duszy
                pd.atBench = false;
                HeroController.instance.RelinquishControl();
                Transition(() => gm.BeginSceneTransition(new GameManager.SceneLoadInfo
                {
                    SceneName = Current.Scene,
                    EntryGateName = Current.Gate,
                    WaitForSceneTransitionCameraFade = true,
                    Visualization = GameManager.SceneLoadVisualizations.Default,
                    AlwaysUnloadUnusedAssets = true
                }));
            }
            catch (Exception e)
            {
                Log.Error("nie udało się ruszyć na arenę: " + e);
                before?.Restore();
                SaveGuard.Blocked = false;
                HeroController.instance.RegainControl();
                stage = Stage.None;
                yield break;
            }
            yield return Arrived();
            if (stage == Stage.Going) stage = Stage.Waiting;
        }

        private void Update()
        {
            GameManager gm = GameManager.SilentInstance;
            if (stage == Stage.None || stage == Stage.Returning || !gm) return;
            if (gm.IsMenuScene()) { Forget(); return; } // wyjście do menu: na dysku został stan sprzed walki
            if (stage == Stage.Going) return;

            if (Time.unscaledTime >= nextSearch) { nextSearch = Time.unscaledTime + 0.25f; Search(); }
            if (arena == null) return;
            if (stage == Stage.Waiting && arena.Started)
            {
                stage = Stage.Fighting;
                HeroController.instance.MaxHealth(); // droga na arenę nie liczy się do walki
            }
            if (stage == Stage.Fighting)
            {
                if (gm.GameState != GameState.PAUSED) Seconds += Time.unscaledDeltaTime;
                if (arena.Won || Current.IsDefeated) { stage = Stage.Won; wonAt = Time.time; Protect(true); }
            }
            else if (stage == Stage.Won && Time.time - wonAt >= AfterWin) StartCoroutine(Return(Outcome.Won));
        }

        private static void Search()
        {
            arena = arena ?? Arena.Find(Current);
            foreach (HealthManager h in FindObjectsByType<HealthManager>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                if (Current.Enemies.Contains(h.name) && !enemies.Contains(h)) enemies.Add(h);
        }

        private static void Protect(bool on) => PlayerData.instance.isInvincible = on;

        // ---------- powrót ----------

        private IEnumerator Return(Outcome outcome)
        {
            GameManager gm = GameManager.instance;
            HeroController hero = HeroController.instance;
            stage = Stage.Returning;
            Protect(true);
            hero.playerData.disablePause = true;
            if (outcome != Outcome.Lost)
            {
                hero.IgnoreInput();
                hero.RelinquishControl();
                gm.cameraCtrl.FreezeInPlace(true);
                gm.cameraCtrl.FadeOut(CameraFadeType.LEVEL_TRANSITION);
                yield return new WaitForSeconds(0.5f);
            }
            float limit = Time.realtimeSinceStartup + 20;
            while (gm.IsInSceneTransition && Time.realtimeSinceStartup < limit) yield return null;

            StaticVariableList.Clear();
            EventRegister.SendEvent("MAGGOT RESET");
            hero.ClearEffects();
            before.Restore(); // miejsce powrotu
            gm.playerData.silk = 0;
            gm.playerData.silkParts = 0;
            gm.NextSceneWillActivate += RestoreAgain;
            Transition(() => gm.ReadyForRespawn(true));
            yield return Arrived();
            gm.NextSceneWillActivate -= RestoreAgain;
            before.RestoreSilk();
            Boss boss = Current;
            Forget();
            Log.Info("koniec walki: " + boss.Journal + ", " + outcome + ", czas " + Seconds.ToString("0.00") + ", trafienia " + Hits);
            Finished?.Invoke(boss, outcome, Seconds, Hits);
        }

        /// <summary>Arena do ostatniej chwili dopisuje swój stan (otwarta brama, pokonany boss), więc wyłączamy ją i przywracamy postęp tuż przed nową lokacją.</summary>
        private static void RestoreAgain()
        {
            GameManager.instance.NextSceneWillActivate -= RestoreAgain;
            for (int i = 0; i < SceneManager.sceneCount; i++)
            {
                Scene s = SceneManager.GetSceneAt(i);
                if (!s.isLoaded) continue;
                foreach (GameObject root in s.GetRootGameObjects())
                {
                    try { root.SetActive(false); }
                    catch (Exception e) { Log.Error("arena, " + root.name + ": " + e.Message); }
                }
            }
            before.Restore();
            PlayerData.instance.silk = 0;
            PlayerData.instance.silkParts = 0;
        }

        private static void Forget()
        {
            stage = Stage.None;
            before = null;
            Current = null;
            arena = null;
            enemies.Clear();
            owed.Clear();
            SaveGuard.Blocked = false;
        }

        private static void Transition(Action go)
        {
            ownTransition = true;
            try { go(); }
            finally { ownTransition = false; }
        }

        private static IEnumerator Arrived()
        {
            GameManager gm = GameManager.instance;
            float limit = Time.realtimeSinceStartup + 60;
            yield return null;
            while ((gm.IsInSceneTransition || !gm.HasFinishedEnteringScene) && Time.realtimeSinceStartup < limit) yield return null;
        }

        // ---------- wpięcia w grę ----------

        /// <summary>Zastępuje obsługę śmierci: bez kokonu, utraty paciorków i zapisu.</summary>
        [HarmonyPatch(typeof(GameManager), nameof(GameManager.PlayerDead))]
        private static class HeroDied
        {
            private static bool Prefix(GameManager __instance, float waitTime, ref IEnumerator __result)
            {
                if (!Running) return true;
                __result = After(__instance, waitTime);
                return false;
            }

            private static IEnumerator After(GameManager gm, float waitTime)
            {
                gm.cameraCtrl.FreezeInPlace(true);
                Outcome outcome = stage == Stage.Won ? Outcome.Won : Outcome.Lost;
                stage = Stage.Returning;
                yield return new WaitForSeconds(waitTime);
                instance.StartCoroutine(instance.Return(outcome == Outcome.Won ? Outcome.Won : Outcome.Lost));
            }
        }

        /// <summary>Wyjście z areny inną drogą kończy powtórkę, żeby nikt nie chodził po świecie z wyłączonym zapisem.</summary>
        [HarmonyPatch(typeof(GameManager), nameof(GameManager.BeginSceneTransition))]
        private static class LeavingRoom
        {
            private static bool Prefix()
            {
                if (!Running || ownTransition) return true;
                if (stage != Stage.Returning) instance.StartCoroutine(instance.Return(stage == Stage.Won ? Outcome.Won : Outcome.Left));
                return false;
            }
        }

        /// <summary>
        /// Większe zdrowie to mniejsze ciosy: progi kolejnych faz są w grze zapisane w punktach zdrowia,
        /// więc przy podniesionym zdrowiu wypadałyby za późno. Ułamki przechodzą na następny cios.
        /// </summary>
        [HarmonyPatch(typeof(HealthManager), "ApplyDamageScaling")]
        private static class BossHurt
        {
            private static void Postfix(HealthManager __instance, ref HitInstance __result)
            {
                if (!Running || Current.Final || HealthPercent == 100 || __result.DamageDealt <= 0 || !enemies.Contains(__instance)) return;
                owed.TryGetValue(__instance, out float rest);
                float exact = __result.DamageDealt * 100f / HealthPercent + rest;
                int dealt = Mathf.Max(1, Mathf.FloorToInt(exact));
                owed[__instance] = exact - dealt;
                __result.DamageDealt = dealt;
            }
        }

        [HarmonyPatch(typeof(HeroController), nameof(HeroController.TakeDamage))]
        private static class HeroHurt
        {
            private static void Prefix(ref int damageAmount, HazardType hazardType)
            {
                if (Running && !Current.Final && damageAmount > 0 && hazardType == HazardType.ENEMY) damageAmount *= DamageMultiplier;
            }
        }

        /// <summary>No hit znaczy: ani razu nie ubyło zdrowia. Strata niebieskich masek też się liczy.</summary>
        [HarmonyPatch(typeof(PlayerData), nameof(PlayerData.TakeHealth))]
        private static class HealthLost
        {
            private static int depth;
            private static void Prefix(int amount) { if (depth++ == 0 && amount > 0 && Clock) Hits++; }
            private static void Finalizer() => depth--;
        }
    }
}
