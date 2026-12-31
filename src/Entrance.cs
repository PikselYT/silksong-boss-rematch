using System.Collections;
using System.Linq;
using HarmonyLib;
using HutongGames.PlayMaker;
using HutongGames.PlayMaker.Actions;
using UnityEngine;

namespace PikselytMod
{
    /// <summary>
    /// Wszystko, co w grze dzieje się przed wejściem bossa (budzenie się, kapliczki, rozmowy, dojście), leci pod zasłoną:
    /// szybciej, po cichu i bez udziału gracza. Zasłona schodzi, gdy boss zaryczy albo gra pokaże jego imię.
    /// </summary>
    internal static class Entrance
    {
        /// <summary>Ile razy szybciej leci gra pod zasłoną. Fizyka liczy wtedy więcej kroków, a nie dłuższe, więc nic nie przelatuje przez ściany.</summary>
        private const float Speed = 8f;
        /// <summary>Boss walczy, a nie zaryczał: tyle sekund gry czekamy, zanim uznamy, że nie ryczy wcale.</summary>
        private const float Silent = 8f;
        /// <summary>Walka nie rusza: po tylu sekundach gry oddajemy sterowanie, żeby gracz mógł ją zacząć sam.</summary>
        private const float GiveUp = 40f;
        /// <summary>Dalej od startu Hornet mogła się znaleźć tylko dlatego, że gra cofnęła ją z kolców albo bagna.</summary>
        private const float Thrown = 12f;
        /// <summary>Tyle sekund po odsłonięciu nic nie rani: gracz musi najpierw zobaczyć, gdzie stoi i skąd leci cios.</summary>
        private const float Grace = 1f;
        private const float FirstNudge = 3f, NudgeEvery = 4f;

        /// <summary>Trwa przewijanie wstępu, ekran jest zasłonięty.</summary>
        public static bool Hidden { get; private set; }
        /// <summary>Po czym poznaliśmy wejście bossa, do dziennika.</summary>
        public static string Sign { get; private set; }

        private static bool rush;
        private static float volume, since, startedAt, nextNudge, safeUntil;

        public static void Begin()
        {
            Hidden = true;
            Sign = null;
            since = Time.time;
            startedAt = -1;
            nextNudge = since + FirstNudge;
            Rush(true);
            volume = AudioListener.volume;
            AudioListener.volume = 0;
            PlayerData.instance.isInvincible = true;
            PlayerData.instance.disablePause = true;
            HeroController.instance.IgnoreInput();
        }

        /// <summary>Wołane co klatkę pod zasłoną.</summary>
        public static void Watch(Arena arena, Boss boss, MonoBehaviour runner)
        {
            if (!Hidden) return;
            Answer(boss);
            if (!arena.Started && !HeroController.instance.cState.hazardDeath && !HeroController.instance.cState.hazardRespawning
                && Vector2.Distance(HeroController.instance.transform.position, boss.Start) > Thrown)
            {
                Log.Info("Hornet odrzucona ze startu do " + (Vector2)HeroController.instance.transform.position + ", wraca na arenę");
                Rematch.PutAtStart();
            }
            if (arena.Started)
            {
                if (startedAt < 0) startedAt = Time.time;
                if (boss.NoRoar || Time.time - startedAt > Silent) Show("bez ryku");
            }
            else if (Time.time - since > GiveUp) Show(null);
            else if (Time.time >= nextNudge) { nextNudge = Time.time + NudgeEvery; runner.StartCoroutine(Nudge()); }
        }

        /// <summary>Zdejmuje zasłonę. Bez znaku walka się nie zaczęła i gracz ma do niej dojść sam.</summary>
        private static void Show(string sign)
        {
            float took = Time.time - since;
            Stop();
            Sign = sign;
            safeUntil = Time.time + Grace;
            Brighten();
            PlayerData.instance.isInvincible = false;
            PlayerData.instance.disablePause = false;
            HeroController.instance.AcceptInput();
            GameCameras.instance.HUDIn(); // część wstępów chowa pasek życia do końca rozmowy
            Rematch.Dark("odsłonięte");
            Log.Info("wejście bossa: " + (sign ?? "nie nastąpiło") + ", po " + took.ToString("0.0") + " s gry");
        }

        /// <summary>Przy niektórych wejściach (łódź, przebudzenie) ekran rozjaśnia dopiero scena, którą pomijamy.</summary>
        private static void Brighten()
        {
            GameManager gm = GameManager.instance;
            string state = gm.screenFader_fsm.ActiveStateName;
            if (state == "Normal") return;
            Log.Info("ekran jeszcze ciemny (" + state + "), rozjaśniam");
            gm.FadeSceneIn();
        }

        /// <summary>Przyspiesza grę, póki ekran jest czarny. Nie wołać przy zmianie lokacji: Hornet potrafi się wtedy w niej zaklinować na 20 sekund. Można wołać wiele razy.</summary>
        private static void Rush(bool on)
        {
            if (on == rush) return;
            rush = on;
            TimeManager.DebugTimeScale = TimeManager.DebugTimeScale; // gra przelicza tempo
        }

        /// <summary>Przywraca czas i dźwięk. Można wołać zawsze.</summary>
        public static void Stop()
        {
            Rush(false);
            if (!Hidden) return;
            Hidden = false;
            AudioListener.volume = volume;
        }

        /// <summary>Odpowiada za gracza tam, gdzie wstęp czeka na przycisk.</summary>
        private static void Answer(Boss boss)
        {
            if (boss.Then == null) return;
            string[] way = boss.Then.Split('/');
            PlayMakerFSM fsm = Object.FindObjectsByType<PlayMakerFSM>(FindObjectsSortMode.None).FirstOrDefault(f => f.name == way[0] && f.FsmName == way[1]);
            if (fsm && fsm.ActiveStateName == way[2]) fsm.SendEvent(way[3]);
        }

        /// <summary>
        /// Strefa startu widzi tylko moment wejścia. Jeśli arena była wtedy jeszcze niegotowa, Hornet „wchodzi" drugi raz, nie ruszając się z miejsca.
        /// </summary>
        private static IEnumerator Nudge()
        {
            Rigidbody2D body = HeroController.instance.Body;
            body.simulated = false;
            yield return new WaitForFixedUpdate();
            yield return new WaitForFixedUpdate();
            body.simulated = true;
        }

        private static void Heard(FsmStateAction action, string sign, bool anyone)
        {
            Boss boss = Rematch.Current;
            GameObject who = action.Owner;
            if (!Hidden || boss == null || !who || !(anyone || boss.Enemies.Contains(who.name) || who.name == boss.Herald)) return;
            Show(sign);
        }

        [HarmonyPatch(typeof(StartRoarEmitter), nameof(StartRoarEmitter.OnEnter))]
        public static class Roar { private static void Prefix(StartRoarEmitter __instance) => Heard(__instance, "ryk", false); }

        [HarmonyPatch(typeof(StartRoarEmitterV2), nameof(StartRoarEmitterV2.OnEnter))]
        public static class RoarV2 { private static void Prefix(StartRoarEmitterV2 __instance) => Heard(__instance, "ryk", false); }

        [HarmonyPatch(typeof(DisplayBossTitle), nameof(DisplayBossTitle.OnEnter))]
        public static class Title { private static void Prefix(DisplayBossTitle __instance) => Heard(__instance, "tytuł", true); }

        /// <summary>Gra bez trybu kodów obcina każde tempo powyżej zwykłego, więc nasze dokładamy po niej.</summary>
        [HarmonyPatch(typeof(TimeManager), "UpdateTimeScale")]
        public static class Faster { private static void Postfix() { if (rush && Time.timeScale > 0 && Time.timeScale <= 1) Time.timeScale *= Speed; } }

        /// <summary>Pod zasłoną nic nie rani. Wpis w dzienniku zdradza, że miejsce startu jest złe.</summary>
        [HarmonyPatch(typeof(HeroController), nameof(HeroController.TakeDamage))]
        public static class Shield
        {
            private static bool Prefix(GameObject go, GlobalEnums.HazardType hazardType)
            {
                if (!Hidden) return Rematch.Current == null || Time.time >= safeUntil;
                Log.Info("pod zasłoną raniłoby: " + (go ? go.name : "?") + ", " + hazardType);
                return false;
            }
        }
    }
}
