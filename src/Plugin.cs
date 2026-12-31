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

            var health = Config.Bind("Walki", "ZdrowieBossa", BossHealth.Zwykle, Describe(Texts.T.Health, Texts.T.HealthInfo, "100%|150%|200%|300%"));
            Rematch.HealthPercent = (int)health.Value;
            health.SettingChanged += (s, e) => Rematch.HealthPercent = (int)health.Value;

            var damage = Config.Bind("Walki", "ObrazeniaBossa", BossDamage.Zwykle, Describe(Texts.T.Damage, Texts.T.DamageInfo, "x1|x2|x3"));
            Rematch.DamageMultiplier = (int)damage.Value;
            damage.SettingChanged += (s, e) => Rematch.DamageMultiplier = (int)damage.Value;
            Panel.Install();
        }

        private static ConfigDescription Describe(Texts.T name, Texts.T info, string values) =>
            new ConfigDescription(Texts.Polish(info), null, Texts.Tags(name, info, values));
    }

    public enum BossHealth { Zwykle = 100, Poltora = 150, Podwojne = 200, Potrojne = 300 }
    public enum BossDamage { Zwykle = 1, Podwojne = 2, Potrojne = 3 }
}
