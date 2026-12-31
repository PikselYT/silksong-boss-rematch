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
    /// Przebieg jednej powtórki: ławka, arena, walka, podsumowanie na arenie, ławka. Postęp gry jest odłożony na bok przed wyjściem
    /// i wraca w całości, niezależnie od tego, jak walka się skończy.
    /// </summary>
    internal class Rematch : MonoBehaviour
    {
        private const float AfterWin = 3f, AfterLastBlow = 1.5f; // tyle widać padającego bossa, zanim pojawi się podsumowanie

        private enum Stage { None, Going, Waiting, Fighting, Won, Dying, Concluded, Returning }

        public static int HealthPercent = 100, ExtraDamage = 0;
        /// <summary>Walka bez trafienia: pierwsze trafienie od razu ją kończy.</summary>
        public static bool NoHit { get; private set; }

        public static Boss Current { get; private set; }
        public static float Seconds { get; private set; }
        public static int Hits { get; private set; }
        public static bool Running => stage != Stage.None;
        public static bool Clock => stage == Stage.Fighting || stage == Stage.Won;
        /// <summary>Walka rozstrzygnięta, Hornet czeka na arenie na wybór z podsumowania.</summary>
        public static bool Concluded => stage == Stage.Concluded;
        /// <summary>Zasłona ekranu: od wyruszenia do chwili, gdy Hornet stoi już przed areną, i w drodze powrotnej.</summary>
        public static bool Hidden => chained || stage == Stage.Going || stage == Stage.Returning || stage == Stage.Waiting && (!placed || Entrance.Hidden);
        /// <summary>Bossowie pokonani przed tą walką.</summary>
        public static Boss[] Choices { get; private set; } = new Boss[0];
        /// <summary>Walka rozstrzygnięta: boss, wynik, czas, trafienia, nowy rekord. Hornet jest wtedy jeszcze na arenie.</summary>
        public static event Action<Boss, Outcome, float, int, bool> Finished;

        private const float PlaceLimit = 10f, BenchLimit = 15f;
        private static bool chained; // po powrocie od razu rusza następna walka, ławki nie widać
        public static int UsedHealth => health;
        public static int UsedDamage => damage;
        private static Stage stage;
        private static bool placed, kicked, dead;
        private const float KickDelay = 1.5f;
        private static float placedAt;
        private static int health, damage; // ustawienia z chwili startu, zmiana w pauzie nie rusza trwającej walki
        private static Rematch instance;
        private static Snapshot before;
        private static bool ownTransition;
        private static readonly List<HealthManager> enemies = new List<HealthManager>();
        private static readonly HashSet<string> seen = new HashSet<string>();
        private const float DeadLongEnough = 1.5f;
        private static float deadAt = -1, deadSince;
        private static Arena arena;
        private static PlayMakerFSM story;
        private static readonly List<PlayMakerFSM> frozen = new List<PlayMakerFSM>();
        private static readonly Dictionary<HealthManager, float> owed = new Dictionary<HealthManager, float>();
        private float nextSearch, wonAt, arrivedAt;

        public static void Install(Harmony harmony)
        {
            var go = new GameObject(ModInfo.Id + ".Rematch") { hideFlags = HideFlags.HideAndDontSave };
            DontDestroyOnLoad(go);
            instance = go.AddComponent<Rematch>();
            harmony.PatchAll(typeof(Arena.Waves.FirstWave));
            harmony.PatchAll(typeof(HeroDied));
            foreach (Type t in new[] { typeof(Entrance.Roar), typeof(Entrance.RoarV2), typeof(Entrance.Title), typeof(Entrance.Shield), typeof(Entrance.Faster) }) harmony.PatchAll(t);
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
            if (!Switch.On) return "mod jest wyłączony w opcjach";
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
            Choices = Boss.Beaten().ToArray();
            Seconds = 0;
            Hits = 0;
            enemies.Clear(); seen.Clear(); deadAt = -1;
            arena = null;
            story = null;
            frozen.Clear();
            owed.Clear();
            placed = kicked = false;
            health = boss.Final ? 100 : HealthPercent;
            NoHit = Panel.NoHit;
            damage = boss.Final || NoHit ? 0 : ExtraDamage;
            stage = Stage.Going;
            darkFrom = Time.realtimeSinceStartup;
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
                Dark("zapis gry");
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
                    AlwaysUnloadUnusedAssets = false // gra i tak sprząta, gdy pamięci jest mało; za każdym razem to sekunda czarnego ekranu więcej
                }));
            }
            catch (Exception e)
            {
                Log.Error("nie udało się ruszyć na arenę: " + e);
                Entrance.Stop();
                before?.Restore();
                SaveGuard.Blocked = false;
                HeroController.instance.RegainControl();
                stage = Stage.None;
                yield break;
            }
            yield return Arrived();
            Dark("Hornet weszła");
            if (stage == Stage.Going) { arrivedAt = Time.unscaledTime; stage = Stage.Waiting; }
        }

        private void Update()
        {
            GameManager gm = GameManager.SilentInstance;
            if (stage == Stage.None || stage == Stage.Returning || !gm) return;
            if (gm.IsMenuScene()) { Forget(); return; } // wyjście do menu: na dysku został stan sprzed walki
            if (stage == Stage.Going || stage == Stage.Dying || stage == Stage.Concluded) return;

            if (Time.unscaledTime >= nextSearch) { nextSearch = Time.unscaledTime + 0.25f; Search(); }
            if (stage == Stage.Waiting && !placed)
            {
                if (arena != null) Place();
                else if (Time.unscaledTime - arrivedAt > PlaceLimit) { Log.Error("arena się nie wczytała, Hornet zostaje przy wejściu"); placed = true; Entrance.Stop(); }
            }
            if (arena == null) return;
            if (stage == Stage.Waiting && placed && !kicked && Time.time - placedAt > KickDelay) Kick();
            if (stage == Stage.Waiting && placed) Entrance.Watch(arena, Current, this);
            if (stage == Stage.Waiting && !Entrance.Hidden && (arena.Started || Entrance.Sign != null))
            {
                stage = Stage.Fighting;
                HeroController.instance.MaxHealth(); // droga na arenę nie liczy się do walki
            }
            if (stage == Stage.Fighting)
            {
                if (gm.GameState != GameState.PAUSED) Seconds += Time.unscaledDeltaTime;
                if (LastBlow()) { stage = Stage.Won; wonAt = Time.time - AfterWin + AfterLastBlow; Protect(true); }
                else if (arena.Won || Current.TracksWin && Current.IsDefeated || AllDead()) { stage = Stage.Won; wonAt = Time.time; Protect(true); }
            }
            else if (stage == Stage.Won && Time.time - wonAt >= AfterWin) Conclude(Outcome.Won);
        }

        private static float darkFrom;
        /// <summary>Ile prawdziwych sekund gracz patrzy już na czarny ekran, do dziennika.</summary>
        internal static void Dark(string step) => Log.Info("ciemno " + (Time.realtimeSinceStartup - darkFrom).ToString("0.00") + " s: " + step);

        /// <summary>Przenosi Hornet z wejścia lokacji tuż przed arenę, z pełnym zdrowiem.</summary>
        private static void Place()
        {
            placed = true;
            placedAt = Time.time;
            Dark("na miejscu");
            arena.SkipToBoss(Current);
            PutAtStart();
            Entrance.Begin();
        }

        /// <summary>Stawia Hornet na ziemi w miejscu startu.</summary>
        internal static void PutAtStart()
        {
            HeroController hero = HeroController.instance;
            Vector3 ground = Current.InAir ? (Vector3)Current.Start : Ground(hero);
            hero.transform.position = new Vector3(ground.x, ground.y, hero.transform.position.z);
            hero.Body.linearVelocity = Vector2.zero;
            hero.SetHazardRespawn(hero.transform.position, hero.cState.facingRight); // z lawy i kolców wraca się na arenę, a nie do wejścia lokacji
            hero.MaxHealth();
            GameManager.instance.cameraCtrl.SnapTo(ground.x, ground.y);
        }

        /// <summary>Ziemia pod startem, a gdy jest tam przepaść albo bagno, najbliższa ziemia obok.</summary>
        private static Vector3 Ground(HeroController hero)
        {
            const float deep = 8, far = 12;
            for (float away = 0; away <= far; away += 0.5f)
                foreach (float x in new[] { away, -away })
                {
                    Vector3 at = hero.FindGroundPoint(Current.Start + new Vector2(x, 0), true);
                    if (Mathf.Abs(at.y - Current.Start.y) > deep) continue;
                    if (away > 0) Log.Info("pod startem nie ma ziemi, Hornet staje " + x + " obok");
                    return at;
                }
            return Current.Start;
        }

        /// <summary>Budzi bossa, który inaczej czekałby na rozmowę.</summary>
        private static void Kick()
        {
            kicked = true;
            if (Current.Kick == null || arena.Started) return;
            string[] way = Current.Kick.Split('/');
            PlayMakerFSM fsm = FindObjectsByType<PlayMakerFSM>(FindObjectsSortMode.None).FirstOrDefault(f => f.name == way[0] && f.FsmName == way[1]);
            if (fsm) fsm.SetState(way[2]);
            else Log.Error("nie ma automatu " + Current.Kick);
        }

        /// <summary>Boss dostał ostatni cios. Zatrzymuje go w tej chwili, zanim gra zabierze Hornet do sceny fabularnej.</summary>
        private static bool LastBlow()
        {
            if (!story || story.ActiveStateName != Current.LastBlow.Split('/')[2]) return false;
            story.enabled = false;
            frozen.Add(story);
            return true;
        }

        /// <summary>
        /// Po wygranej arena ma zostać taka, jak w walce: bez ławek, nagród i scen, które gra dokłada później.
        /// Automaty zatrzymanych obiektów wracają do życia przy sprzątaniu, bo część z nich gra używa ponownie.
        /// </summary>
        private static void FreezeArena()
        {
            foreach (PlayMakerFSM f in FindObjectsByType<PlayMakerFSM>(FindObjectsSortMode.None))
            {
                if (!f.enabled || !Current.Rooms.Any(r => string.Equals(r, f.gameObject.scene.name, StringComparison.OrdinalIgnoreCase))) continue;
                f.enabled = false;
                frozen.Add(f);
            }
        }

        private static void Search()
        {
            if (!story && Current.LastBlow != null)
            {
                string[] way = Current.LastBlow.Split('/');
                story = FindObjectsByType<PlayMakerFSM>(FindObjectsInactive.Include, FindObjectsSortMode.None).FirstOrDefault(f => f.name == way[0] && f.FsmName == way[1]);
            }
            arena = arena ?? Arena.Find(Current);
            foreach (HealthManager h in FindObjectsByType<HealthManager>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                if (Current.Enemies.Contains(h.name) && !enemies.Contains(h)) { enemies.Add(h); seen.Add(h.name); }
        }

        /// <summary>
        /// Część aren zapisuje wygraną dopiero po scence albo zebraniu nagrody. Wystarczy więc, że wszyscy bossowie nie żyją od chwili.
        /// Liczy się czas ostatniej śmierci, bez tego czekania.
        /// </summary>
        private bool AllDead()
        {
            bool dead = !Current.Revives && Current.Enemies.All(seen.Contains) && enemies.All(h => !h || h.isDead);
            if (!dead) { deadAt = -1; return false; }
            if (deadAt < 0) { deadAt = Seconds; deadSince = Time.time; }
            if (Time.time - deadSince < DeadLongEnough) return false;
            Seconds = deadAt;
            return true;
        }

        private static void Protect(bool on) => PlayerData.instance.isInvincible = on;

        // ---------- koniec walki i powrót ----------

        /// <summary>Zapisuje wynik i zostawia Hornet na arenie, dopóki gracz nie wybierze, co dalej. Przerwana walka wraca na ławkę od razu.</summary>
        private void Conclude(Outcome outcome)
        {
            Boss boss = Current;
            Log.Info("koniec walki: " + boss.Journal + ", " + outcome + ", czas " + Seconds.ToString("0.00") + ", trafienia " + Hits + (NoHit ? ", bez trafienia" : ""));
            bool record = Seconds > 0 && Records.Add(boss, NoHit, health, damage, outcome, Seconds);
            dead = outcome == Outcome.Lost;
            stage = Stage.Concluded;
            Entrance.Stop();
            if (outcome == Outcome.Left || Finished == null) { Leave(null); return; }
            Protect(true);
            PlayerData.instance.disablePause = true;
            if (outcome == Outcome.Won) FreezeArena();
            if (!dead)
            {
                HeroController.instance.IgnoreInput();
                HeroController.instance.RelinquishControl();
            }
            try { Finished(boss, outcome, Seconds, Hits, record); }
            catch (Exception e) { Log.Error("podsumowanie się nie pokazało: " + e); Leave(null); }
        }

        /// <summary>Kończy pobyt na arenie. Z następnym bossem rusza od razu do niego, bez pokazywania ławki.</summary>
        public static void Leave(Boss next)
        {
            if (stage != Stage.Concluded) return;
            chained = next != null;
            instance.StartCoroutine(instance.LeaveFor(next));
        }

        private IEnumerator LeaveFor(Boss next)
        {
            yield return Return();
            if (next == null) yield break;
            float limit = Time.unscaledTime + BenchLimit;
            while (WhyNot() != null && Time.unscaledTime < limit) yield return null;
            TryStart(next);
            chained = false;
        }

        private IEnumerator Return()
        {
            GameManager gm = GameManager.instance;
            HeroController hero = HeroController.instance;
            stage = Stage.Returning;
            Protect(true);
            hero.playerData.disablePause = true;
            if (!dead)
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
            hero.SetBlockFsmMove(false);
            GameCameras.instance.HUDIn(); // ostatni cios u części bossów chowa pasek życia
            Forget();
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
            foreach (PlayMakerFSM f in frozen) if (f) f.enabled = true;
            frozen.Clear();
            before.Restore();
            PlayerData.instance.silk = 0;
            PlayerData.instance.silkParts = 0;
        }

        private static void Forget()
        {
            Entrance.Stop();
            stage = Stage.None;
            before = null;
            Current = null;
            arena = null;
            enemies.Clear(); seen.Clear(); deadAt = -1;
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
                stage = Stage.Dying;
                yield return new WaitForSeconds(waitTime);
                instance.Conclude(outcome);
                dead = true;
            }
        }

        /// <summary>Wyjście z areny inną drogą kończy powtórkę, żeby nikt nie chodził po świecie z wyłączonym zapisem.</summary>
        [HarmonyPatch(typeof(GameManager), nameof(GameManager.BeginSceneTransition))]
        private static class LeavingRoom
        {
            private static bool Prefix()
            {
                if (!Running || ownTransition) return true;
                if (stage == Stage.Won || stage == Stage.Fighting || stage == Stage.Waiting) instance.Conclude(stage == Stage.Won ? Outcome.Won : Outcome.Left);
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
                if (!Running || health == 100 || __result.DamageDealt <= 0 || !enemies.Contains(__instance)) return;
                owed.TryGetValue(__instance, out float rest);
                float exact = __result.DamageDealt * 100f / health + rest;
                int dealt = Mathf.Max(1, Mathf.FloorToInt(exact));
                owed[__instance] = exact - dealt;
                __result.DamageDealt = dealt;
            }
        }

        [HarmonyPatch(typeof(HeroController), nameof(HeroController.TakeDamage))]
        private static class HeroHurt
        {
            private const DamagePropertyFlags Fixed = DamagePropertyFlags.Flame | DamagePropertyFlags.Void;

            private static void Prefix(ref int damageAmount, HazardType hazardType, ref DamagePropertyFlags damagePropertyFlags)
            {
                if (!Running || damage == 0 || damageAmount <= 0 || hazardType != HazardType.ENEMY && hazardType != HazardType.EXPLOSION) return;
                if ((damagePropertyFlags & Fixed) != 0 && (damagePropertyFlags & DamagePropertyFlags.HazardDamageOverride) == 0)
                {
                    // ogień i pustka zawsze zabierają 2; bez tego znacznika gra wpisałaby 2 już po naszej dopłacie
                    damageAmount = 2;
                    damagePropertyFlags |= DamagePropertyFlags.HazardDamageOverride;
                }
                damageAmount += damage;
            }
        }

        /// <summary>
        /// Trafienie znaczy: ubyło zdrowia, także niebieskiego. W walce bez trafienia od razu spada do zera, więc gra sama kończy ją śmiercią;
        /// ani niebieskie maski, ani Pęknięta Maska nie ratują. Ciosy już po śmierci bossa nie liczą się.
        /// </summary>
        [HarmonyPatch(typeof(PlayerData), nameof(PlayerData.TakeHealth))]
        private static class HealthLost
        {
            private static int depth;
            private static void Prefix(int amount) { if (depth++ == 0 && amount > 0 && Clock) Hits++; }
            private static void Postfix(PlayerData __instance, int amount)
            {
                if (depth == 1 && amount > 0 && NoHit && stage == Stage.Fighting && deadAt < 0) __instance.health = __instance.healthBlue = 0;
            }
            private static void Finalizer() => depth--;
        }
    }
}
