using System;
using BepInEx;
using BepInEx.Configuration;
using HarmonyLib;
using UnityEngine.InputSystem;

namespace PikselytMod
{
    [BepInPlugin(ModInfo.Id, ModInfo.Nazwa, ModInfo.Wersja)]
    public class Plugin : BaseUnityPlugin
    {
        private readonly Harmony harmony = new Harmony(ModInfo.Id);

        /// <summary>Części moda startują osobno. Gdy aktualizacja gry zepsuje jedną, pozostałe działają dalej, a w logu jest powód.</summary>
        private void Awake()
        {
            Start("włącznik", () => Switch.Install(Config));
            // Bez działającej ochrony zapisu walki nie mogą ruszyć.
            if (Start("ochrona zapisu", () => SaveGuard.Install(harmony)) && Start("walki", () => Rematch.Install(harmony))) { if (Start("lista i licznik", StartPanel)) Start("menu pauzy", () => PauseEntry.Install(harmony)); }
            PatchCheck.Watch(harmony);
            Log.Info("załadowany, wersja " + ModInfo.Wersja);
        }

        private static bool Start(string part, Action start)
        {
            try { start(); return true; }
            catch (Exception e)
            {
                Log.Error("część „" + part + "” nie działa z tą wersją gry, reszta moda działa dalej: " + e);
                return false;
            }
        }

        private void StartPanel()
        {
            var key = Config.Bind("Walki", "KlawiszListy", Key.F7, Describe(Texts.T.List, Texts.T.ListInfo, null));
            Panel.Hotkey = key.Value;
            key.SettingChanged += (s, e) => Panel.Hotkey = key.Value;

            Panel.Kind = Config.Bind("Walki", "RodzajWalki", FightKind.Zwykla, Describe(Texts.T.Kind, Texts.T.KindInfo, null, Texts.T.Normal, Texts.T.Clean));

            var health = Panel.Health = Config.Bind("Walki", "ZdrowieBossa", BossHealth.Zwykle, Describe(Texts.T.Health, Texts.T.HealthInfo, "100%|150%|200%|300%"));
            Rematch.HealthPercent = (int)health.Value;
            health.SettingChanged += (s, e) => Rematch.HealthPercent = (int)health.Value;

            var damage = Panel.Damage = Config.Bind("Walki", "ObrazeniaBossa", BossDamage.Zwykle, Describe(Texts.T.Damage, Texts.T.DamageInfo, "+0|+1|+2|+3"));
            Rematch.ExtraDamage = (int)damage.Value;
            damage.SettingChanged += (s, e) => Rematch.ExtraDamage = (int)damage.Value;
            Panel.Install();
        }

        private static ConfigDescription Describe(Texts.T name, Texts.T info, string values, params Texts.T[] named) =>
            new ConfigDescription(Texts.Polish(info), null, Texts.Tags(name, info, values, named));
    }

    public enum BossHealth { Zwykle = 100, Poltora = 150, Podwojne = 200, Potrojne = 300 }
    /// <summary>O ile masek więcej zabiera cios bossa.</summary>
    public enum BossDamage { Zwykle = 0, Plus1 = 1, Plus2 = 2, Plus3 = 3 }
    public enum FightKind { Zwykla, BezTrafienia }
}
